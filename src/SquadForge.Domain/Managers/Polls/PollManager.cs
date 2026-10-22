using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Constants;
using SquadForge.Entities.Matches;
using SquadForge.Entities.Polls;
using SquadForge.Entities.Teams;
using SquadForge.Enums;
using SquadForge.Models.Polls;
using SquadForge.Ratings;
using SquadForge.Repositories.Polls;
using SquadForge.Repositories.Teams;
using SquadForge.Settings;
using SquadForge.Tallying;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Services;
using Volo.Abp.Settings;

namespace SquadForge.Managers.Polls;

public class PollManager : DomainService
{
    private readonly IPollBallotRepository _ballotRepository;
    private readonly ITeamRepository _teamRepository;
    private readonly PollTallyService _tallyService;
    private readonly ISkillRatingAggregationStrategy _ratingAggregationStrategy;
    private readonly ISettingProvider _settingProvider;

    public PollManager(
        IPollBallotRepository ballotRepository,
        ITeamRepository teamRepository,
        PollTallyService tallyService,
        ISkillRatingAggregationStrategy ratingAggregationStrategy,
        ISettingProvider settingProvider
    )
    {
        _ballotRepository = ballotRepository;
        _teamRepository = teamRepository;
        _tallyService = tallyService;
        _ratingAggregationStrategy = ratingAggregationStrategy;
        _settingProvider = settingProvider;
    }

    public async Task<Poll> CreateSkillAssessmentAsync(Team team, Guid requestedByUserId, PollCreateModel model)
    {
        team.EnsureIsHeadCoach(requestedByUserId);
        EnsureCandidatesBelongTo(team, model.CandidateMemberIds);
        await EnsureValidDeadlineAsync(model.ClosesAt);

        return new Poll(GuidGenerator.Create(), team.Id, null, PollPurpose.SkillAssessment, model, GuidGenerator, team.TenantId);
    }

    /// <summary>
    /// Opens a post-match survey for one side of a completed match. Without explicit candidates the
    /// players on the submitted team sheet are used, falling back to the whole squad.
    /// </summary>
    public async Task<Poll> CreateMatchReviewAsync(Team team, Match match, Guid requestedByUserId, PollCreateModel model)
    {
        team.EnsureIsHeadCoach(requestedByUserId);

        if (!match.IsParticipant(team.Id))
        {
            throw new BusinessException(ExceptionCodes.Match.NotParticipantCoach);
        }

        if (match.Status != MatchStatus.Completed)
        {
            throw new BusinessException(ExceptionCodes.Poll.MatchNotPlayed);
        }

        var candidates = model.CandidateMemberIds.Count > 0
            ? model.CandidateMemberIds
            : GetDefaultMatchCandidates(team, match);

        EnsureCandidatesBelongTo(team, candidates);
        await EnsureValidDeadlineAsync(model.ClosesAt);

        return new Poll(
            GuidGenerator.Create(),
            team.Id,
            match.Id,
            PollPurpose.MatchReview,
            model with { CandidateMemberIds = candidates },
            GuidGenerator,
            team.TenantId
        );
    }

    public void EnsureCanManage(Poll poll, Team team, Guid userId)
    {
        EnsureBelongsTo(poll, team);
        team.EnsureIsHeadCoach(userId);
    }

    /// <summary>Creates the voter's ballot or replaces their previous answers.</summary>
    public async Task<PollBallot> SubmitBallotAsync(
        Poll poll,
        Team team,
        Guid voterUserId,
        IReadOnlyCollection<PollAnswerModel> answers,
        CancellationToken cancellationToken = default
    )
    {
        EnsureBelongsTo(poll, team);
        poll.EnsureAcceptsVotesAt(Clock.Now);

        var voter = team.GetMemberByUserId(voterUserId);
        poll.ValidateBallot(voter.Id, answers);

        var ballot = await _ballotRepository.FindByVoterAsync(poll.Id, voterUserId, includeDetails: true, cancellationToken);
        if (ballot is null)
        {
            ballot = new PollBallot(GuidGenerator.Create(), poll.Id, voterUserId, voter.Id, poll.TenantId);
            ballot.ReplaceAnswers(answers);
            return await _ballotRepository.InsertAsync(ballot, autoSave: true, cancellationToken);
        }

        ballot.ReplaceAnswers(answers);
        return await _ballotRepository.UpdateAsync(ballot, autoSave: true, cancellationToken);
    }

    /// <summary>
    /// Tallies the ballots and freezes the results. For skill assessments the averages are merged
    /// into the players' skill ratings in the same unit of work.
    /// </summary>
    public async Task CloseAsync(Poll poll, CancellationToken cancellationToken = default)
    {
        var tallies = await _ballotRepository.GetAnswerTalliesAsync(poll.Id, cancellationToken);
        var outcomes = _tallyService.Tally(poll, tallies);
        poll.Close(Clock.Now, outcomes);

        if (poll.Purpose == PollPurpose.SkillAssessment)
        {
            await ApplySkillRatingsAsync(poll, outcomes, cancellationToken);
        }
    }

    public async Task ExtendDeadlineAsync(Poll poll, DateTime newClosesAt)
    {
        await EnsureValidDeadlineAsync(newClosesAt);
        poll.ExtendDeadline(newClosesAt);
    }

    /// <summary>Adds squad members to an open poll of their team, e.g. players who joined after it opened.</summary>
    /// <returns>The members that were actually added; members already in the poll are skipped.</returns>
    public IReadOnlyList<Guid> AddCandidates(Poll poll, Team team, IReadOnlyCollection<Guid> memberIds)
    {
        EnsureBelongsTo(poll, team);
        EnsureCandidatesBelongTo(team, memberIds);
        return poll.AddCandidates(memberIds, Clock.Now);
    }

    private async Task ApplySkillRatingsAsync(
        Poll poll,
        IReadOnlyList<PollQuestionOutcome> outcomes,
        CancellationToken cancellationToken
    )
    {
        var team = await _teamRepository.FindAsync(poll.TeamId, includeDetails: true, cancellationToken);
        if (team is null)
        {
            return;
        }

        var minimumVotes = await _settingProvider.GetAsync<int>(SquadForgeSettings.SkillRatingMinimumVotes);
        var attributesByQuestion = poll.Questions
            .Where(q => q.SkillAttribute.HasValue)
            .ToDictionary(q => q.Id, q => q.SkillAttribute!.Value);

        foreach (var outcome in outcomes.Where(o => o.VoteCount >= minimumVotes && o.AverageScore.HasValue))
        {
            if (!attributesByQuestion.TryGetValue(outcome.QuestionId, out var attribute)
                || !team.HasMember(outcome.CandidateMemberId))
            {
                continue;
            }

            team.ApplySkillRating(
                outcome.CandidateMemberId,
                attribute,
                new SkillRatingValue(outcome.AverageScore!.Value, outcome.VoteCount),
                _ratingAggregationStrategy,
                Clock.Now
            );
        }

        await _teamRepository.UpdateAsync(team, cancellationToken: cancellationToken);
    }

    private async Task EnsureValidDeadlineAsync(DateTime closesAt)
    {
        var now = Clock.Now;
        var maxDurationHours = await _settingProvider.GetAsync<int>(SquadForgeSettings.PollMaxDurationHours);

        if (closesAt < now.AddMinutes(PollConstants.MinDurationMinutes) || closesAt > now.AddHours(maxDurationHours))
        {
            throw new BusinessException(ExceptionCodes.Poll.InvalidDeadline)
                .WithData("MinMinutes", PollConstants.MinDurationMinutes)
                .WithData("MaxHours", maxDurationHours);
        }
    }

    private static IReadOnlyList<Guid> GetDefaultMatchCandidates(Team team, Match match)
    {
        var sheet = match.GetParticipants(team.Id)
            .Select(p => p.TeamMemberId)
            .Where(team.HasMember)
            .ToList();

        return sheet.Count > 0 ? sheet : team.Members.Select(m => m.Id).ToList();
    }

    private static void EnsureCandidatesBelongTo(Team team, IEnumerable<Guid> candidateMemberIds)
    {
        foreach (var memberId in candidateMemberIds)
        {
            if (!team.HasMember(memberId))
            {
                throw new BusinessException(ExceptionCodes.Poll.CandidateNotInTeam).WithData("MemberId", memberId);
            }
        }
    }

    private static void EnsureBelongsTo(Poll poll, Team team)
    {
        if (poll.TeamId != team.Id)
        {
            throw new EntityNotFoundException(typeof(Poll), poll.Id);
        }
    }
}
