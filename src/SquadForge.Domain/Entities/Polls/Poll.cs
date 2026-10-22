using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Constants;
using SquadForge.Enums;
using SquadForge.Etos.Polls;
using SquadForge.Extensions;
using SquadForge.Models.Polls;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Guids;
using Volo.Abp.MultiTenancy;

namespace SquadForge.Entities.Polls;

/// <summary>
/// A vote opened by the head coach. One engine serves both use cases:
/// <list type="bullet">
/// <item><see cref="PollPurpose.SkillAssessment"/> - teammates score selected players' skills (pace, passing ...).</item>
/// <item><see cref="PollPurpose.MatchReview"/> - post-match survey: man of the match, fastest, most ambitious ...</item>
/// </list>
/// Ballots live in their own aggregate (<see cref="PollBallot"/>) so voting never locks the poll.
/// Ballots are anonymous: results only ever expose counts and averages.
/// </summary>
public class Poll : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid TeamId { get; private set; }
    public Guid? MatchId { get; private set; }
    public PollPurpose Purpose { get; private set; }
    public string Title { get; private set; } = default!;
    public string? Description { get; private set; }
    public PollStatus Status { get; private set; }
    public DateTime ClosesAt { get; private set; }
    public DateTime? ClosedAt { get; private set; }

    /// <summary>When true only the candidates (e.g. the players who played the match) may vote.</summary>
    public bool RestrictVotingToCandidates { get; private set; }

    private readonly List<PollQuestion> _questions = new();
    public IReadOnlyCollection<PollQuestion> Questions => _questions.OrderBy(q => q.Order).ToList().AsReadOnly();

    private readonly List<PollCandidate> _candidates = new();
    public IReadOnlyCollection<PollCandidate> Candidates => _candidates.AsReadOnly();

    private readonly List<PollQuestionResult> _results = new();
    public IReadOnlyCollection<PollQuestionResult> Results => _results.AsReadOnly();

    protected Poll()
    {
    }

    internal Poll(
        Guid id,
        Guid teamId,
        Guid? matchId,
        PollPurpose purpose,
        PollCreateModel model,
        IGuidGenerator guidGenerator,
        Guid? tenantId = null
    ) : base(id)
    {
        if ((purpose == PollPurpose.MatchReview) != matchId.HasValue)
        {
            throw new ArgumentException("A match review poll needs a match; a skill assessment must not have one.", nameof(matchId));
        }

        TenantId = tenantId;
        TeamId = teamId;
        MatchId = matchId;
        Purpose = purpose;
        Title = Check.NotNullOrWhiteSpace(model.Title, nameof(model.Title), PollConstants.TitleMaxLength).Trim();
        Description = Check.Length(model.Description.TrimToNull(), nameof(model.Description), PollConstants.DescriptionMaxLength);
        ClosesAt = model.ClosesAt;
        RestrictVotingToCandidates = model.RestrictVotingToCandidates;
        Status = PollStatus.Open;

        AddQuestions(model.Questions, guidGenerator);
        InitializeCandidates(model.CandidateMemberIds);

        AddDistributedEvent(new PollOpenedEto
        {
            PollId = Id,
            TeamId = TeamId,
            MatchId = MatchId,
            Purpose = Purpose,
            Title = Title,
            ClosesAt = ClosesAt
        });
    }

    public bool IsCandidate(Guid memberId) => _candidates.Any(c => c.TeamMemberId == memberId);

    public bool IsDue(DateTime now) => Status == PollStatus.Open && now >= ClosesAt;

    public PollQuestion GetQuestion(Guid questionId)
    {
        return _questions.FirstOrDefault(q => q.Id == questionId)
               ?? throw new BusinessException(ExceptionCodes.Poll.QuestionNotFound).WithData("QuestionId", questionId);
    }

    public void EnsureAcceptsVotesAt(DateTime now)
    {
        if (Status != PollStatus.Open)
        {
            throw new BusinessException(ExceptionCodes.Poll.NotOpen);
        }

        if (now >= ClosesAt)
        {
            throw new BusinessException(ExceptionCodes.Poll.VotingPeriodEnded);
        }
    }

    /// <summary>
    /// Checks a ballot against the poll rules: known questions and candidates, no self-votes,
    /// one pick per award question and a 1-10 score for every rating answer.
    /// </summary>
    public void ValidateBallot(Guid voterMemberId, IReadOnlyCollection<PollAnswerModel> answers)
    {
        if (RestrictVotingToCandidates && !IsCandidate(voterMemberId))
        {
            throw new BusinessException(ExceptionCodes.Poll.VoterNotAllowed);
        }

        if (answers.Count == 0)
        {
            throw new BusinessException(ExceptionCodes.Poll.EmptyBallot);
        }

        foreach (var answer in answers)
        {
            ValidateAnswer(voterMemberId, answer);
        }

        if (answers.GroupBy(a => (a.QuestionId, a.CandidateMemberId)).Any(g => g.Count() > 1))
        {
            throw new BusinessException(ExceptionCodes.Poll.DuplicateAnswer);
        }

        var awardQuestionIds = _questions.Where(q => !q.IsScored).Select(q => q.Id).ToHashSet();
        if (answers.Where(a => awardQuestionIds.Contains(a.QuestionId)).GroupBy(a => a.QuestionId).Any(g => g.Count() > 1))
        {
            throw new BusinessException(ExceptionCodes.Poll.AwardAllowsSingleChoice);
        }
    }

    internal void Close(DateTime now, IEnumerable<PollQuestionOutcome> outcomes)
    {
        EnsureIsOpen();

        _results.Clear();
        _results.AddRange(outcomes.Select(outcome => new PollQuestionResult(Id, outcome)));
        Status = PollStatus.Closed;
        ClosedAt = now;
        AddClosedEvent();
    }

    public void Cancel(DateTime now)
    {
        EnsureIsOpen();

        Status = PollStatus.Cancelled;
        ClosedAt = now;
        AddClosedEvent();
    }

    internal void ExtendDeadline(DateTime newClosesAt)
    {
        EnsureIsOpen();
        if (newClosesAt <= ClosesAt)
        {
            throw new BusinessException(ExceptionCodes.Poll.InvalidDeadline);
        }

        ClosesAt = newClosesAt;
    }

    /// <summary>
    /// Lets more members be voted for while voting is still open, typically players who joined the team after the
    /// poll was opened. When voting is restricted to candidates they may vote from now on as well. Members who are
    /// already candidates are skipped; ballots cast so far stay as they are and can be changed to include them.
    /// </summary>
    /// <returns>The members that were actually added.</returns>
    internal IReadOnlyList<Guid> AddCandidates(IEnumerable<Guid> memberIds, DateTime now)
    {
        EnsureAcceptsVotesAt(now);

        var added = memberIds.Distinct().Where(memberId => !IsCandidate(memberId)).ToList();
        if (added.Count == 0)
        {
            return added;
        }

        _candidates.AddRange(added.Select(memberId => new PollCandidate(Id, memberId)));
        AddDistributedEvent(new PollCandidatesAddedEto
        {
            PollId = Id,
            TeamId = TeamId,
            CandidateMemberIds = added
        });

        return added;
    }

    private void ValidateAnswer(Guid voterMemberId, PollAnswerModel answer)
    {
        var question = GetQuestion(answer.QuestionId);

        if (!IsCandidate(answer.CandidateMemberId))
        {
            throw new BusinessException(ExceptionCodes.Poll.CandidateNotInPoll)
                .WithData("MemberId", answer.CandidateMemberId);
        }

        if (answer.CandidateMemberId == voterMemberId)
        {
            throw new BusinessException(ExceptionCodes.Poll.SelfVoteNotAllowed);
        }

        if (!question.IsScored)
        {
            if (answer.Score.HasValue)
            {
                throw new BusinessException(ExceptionCodes.Poll.ScoreNotAllowed);
            }

            return;
        }

        if (!answer.Score.HasValue)
        {
            throw new BusinessException(ExceptionCodes.Poll.ScoreRequired);
        }

        if (answer.Score is < SkillRatingConstants.MinScore or > SkillRatingConstants.MaxScore)
        {
            throw new BusinessException(ExceptionCodes.Poll.ScoreOutOfRange)
                .WithData("Min", SkillRatingConstants.MinScore)
                .WithData("Max", SkillRatingConstants.MaxScore);
        }
    }

    private void AddQuestions(IReadOnlyList<PollQuestionModel> questions, IGuidGenerator guidGenerator)
    {
        if (questions.Count == 0)
        {
            throw new BusinessException(ExceptionCodes.Poll.NoQuestions);
        }

        if (questions.Count > PollConstants.MaxQuestions)
        {
            throw new BusinessException(ExceptionCodes.Poll.TooManyQuestions).WithData("Max", PollConstants.MaxQuestions);
        }

        var allowedTypes = Purpose == PollPurpose.SkillAssessment
            ? new[] { PollQuestionType.SkillRating }
            : new[] { PollQuestionType.Award, PollQuestionType.PerformanceRating };

        if (questions.Any(q => !allowedTypes.Contains(q.Type)))
        {
            throw new BusinessException(ExceptionCodes.Poll.QuestionTypeNotAllowed);
        }

        var ratedAttributes = questions.Where(q => q.SkillAttribute.HasValue).Select(q => q.SkillAttribute!.Value).ToList();
        if (ratedAttributes.Count != ratedAttributes.Distinct().Count())
        {
            throw new BusinessException(ExceptionCodes.Poll.DuplicateSkillAttribute);
        }

        for (var i = 0; i < questions.Count; i++)
        {
            _questions.Add(new PollQuestion(guidGenerator.Create(), Id, i + 1, questions[i]));
        }
    }

    private void InitializeCandidates(IReadOnlyList<Guid> candidateMemberIds)
    {
        var distinctIds = candidateMemberIds.Distinct().ToList();
        if (distinctIds.Count == 0)
        {
            throw new BusinessException(ExceptionCodes.Poll.NoCandidates);
        }

        if (RestrictVotingToCandidates && distinctIds.Count < PollConstants.MinCandidates)
        {
            throw new BusinessException(ExceptionCodes.Poll.NotEnoughCandidates).WithData("Min", PollConstants.MinCandidates);
        }

        _candidates.AddRange(distinctIds.Select(memberId => new PollCandidate(Id, memberId)));
    }

    private void EnsureIsOpen()
    {
        if (Status != PollStatus.Open)
        {
            throw new BusinessException(ExceptionCodes.Poll.NotOpen);
        }
    }

    private void AddClosedEvent()
    {
        AddDistributedEvent(new PollClosedEto
        {
            PollId = Id,
            TeamId = TeamId,
            MatchId = MatchId,
            Purpose = Purpose,
            Status = Status
        });
    }
}
