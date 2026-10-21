using System;
using System.Collections.Generic;
using System.Linq;
using Riok.Mapperly.Abstractions;
using SquadForge.Dtos.Polls;
using SquadForge.Entities.Polls;
using SquadForge.Entities.Teams;
using SquadForge.Enums;
using SquadForge.Localization;
using SquadForge.Models.Polls;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Profiles.Polls;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class PollMapper : ITransientDependency
{
    public const string FormerPlayerKey = "FormerPlayer";

    private readonly SquadForgeEnumLocalizer _enumLocalizer;

    public PollMapper(SquadForgeEnumLocalizer enumLocalizer)
    {
        _enumLocalizer = enumLocalizer;
    }

    public partial PollAnswerDto ToDto(PollAnswer answer);

    public partial PollAnswerModel ToModel(PollAnswerDto dto);

    public PollDto ToDto(Poll poll, Team team, int ballotCount, bool canVote, PollBallot? myBallot)
    {
        var candidates = poll.Candidates
            .Select(candidate =>
            {
                var member = team.Members.FirstOrDefault(m => m.Id == candidate.TeamMemberId);
                return new PollCandidateDto(
                    candidate.TeamMemberId,
                    member?.DisplayName ?? _enumLocalizer.Localize(FormerPlayerKey),
                    member?.ShirtNumber);
            })
            .OrderBy(c => c.DisplayName, StringComparer.CurrentCulture)
            .ToList();

        return new PollDto(
            poll.Id,
            poll.TeamId,
            poll.MatchId,
            poll.Purpose,
            poll.Title,
            poll.Description,
            poll.Status,
            poll.ClosesAt,
            poll.ClosedAt,
            poll.RestrictVotingToCandidates,
            ballotCount,
            canVote,
            poll.Questions.Select(ToQuestionDto).ToList(),
            candidates,
            myBallot?.Answers.Select(ToDto).ToList() ?? [],
            poll.CreationTime
        );
    }

    public PollSummaryDto ToSummaryDto(Poll poll, int ballotCount, bool hasVoted)
    {
        return new PollSummaryDto(
            poll.Id,
            poll.TeamId,
            poll.MatchId,
            poll.Purpose,
            poll.Title,
            poll.Status,
            poll.ClosesAt,
            poll.ClosedAt,
            poll.Questions.Count,
            poll.Candidates.Count,
            ballotCount,
            hasVoted,
            poll.CreationTime
        );
    }

    public PollResultDto ToResultDto(Poll poll, Team team, int ballotCount)
    {
        var questions = poll.Questions
            .Select(question => new PollQuestionResultDto(
                question.Id,
                GetQuestionTitle(question),
                question.Type,
                question.SkillAttribute,
                question.AwardType,
                poll.Results
                    .Where(r => r.QuestionId == question.Id)
                    .OrderBy(r => r.Rank)
                    .Select(r => new PollCandidateResultDto(
                        r.CandidateMemberId,
                        GetMemberName(team, r.CandidateMemberId),
                        r.VoteCount,
                        r.AverageScore,
                        r.Rank,
                        r.IsWinner))
                    .ToList()))
            .ToList();

        return new PollResultDto(poll.Id, poll.Title, poll.Purpose, poll.Status, ballotCount, poll.ClosedAt, questions);
    }

    public string GetQuestionTitle(PollQuestion question)
    {
        if (question.Title is not null)
        {
            return question.Title;
        }

        return question.Type switch
        {
            PollQuestionType.SkillRating => _enumLocalizer.Localize(question.SkillAttribute!.Value),
            PollQuestionType.Award => _enumLocalizer.Localize(question.AwardType ?? MatchAwardType.Custom),
            _ => _enumLocalizer.Localize(question.Type)
        };
    }

    public string GetMemberName(Team team, Guid memberId)
    {
        return team.Members.FirstOrDefault(m => m.Id == memberId)?.DisplayName
               ?? _enumLocalizer.Localize(FormerPlayerKey);
    }

    private PollQuestionDto ToQuestionDto(PollQuestion question)
    {
        return new PollQuestionDto(
            question.Id,
            question.Order,
            question.Type,
            GetQuestionTitle(question),
            question.SkillAttribute,
            question.AwardType
        );
    }
}
