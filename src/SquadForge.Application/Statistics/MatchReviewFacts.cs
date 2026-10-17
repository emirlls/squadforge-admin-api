using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Entities.Polls;
using SquadForge.Enums;

namespace SquadForge.Statistics;

/// <summary>
/// Flattens closed post-match polls into the two facts statistics care about:
/// award wins and performance ratings.
/// </summary>
internal sealed class MatchReviewFacts
{
    public IReadOnlyList<AwardWin> AwardWins { get; }
    public IReadOnlyList<PerformanceRating> PerformanceRatings { get; }
    public IReadOnlyList<AwardOutcome> AwardOutcomes { get; }

    private MatchReviewFacts(
        IReadOnlyList<AwardWin> awardWins,
        IReadOnlyList<PerformanceRating> performanceRatings,
        IReadOnlyList<AwardOutcome> awardOutcomes)
    {
        AwardWins = awardWins;
        PerformanceRatings = performanceRatings;
        AwardOutcomes = awardOutcomes;
    }

    public static MatchReviewFacts From(IEnumerable<Poll> closedMatchReviews)
    {
        var awardWins = new List<AwardWin>();
        var performanceRatings = new List<PerformanceRating>();
        var awardOutcomes = new List<AwardOutcome>();

        foreach (var poll in closedMatchReviews.Where(p => p.Status == PollStatus.Closed))
        {
            foreach (var question in poll.Questions)
            {
                var results = poll.Results.Where(r => r.QuestionId == question.Id).ToList();

                if (question.Type == PollQuestionType.Award)
                {
                    var awardType = question.AwardType ?? MatchAwardType.Custom;
                    var customTitle = awardType == MatchAwardType.Custom ? question.Title : null;
                    var winners = results.Where(r => r.IsWinner).ToList();

                    awardWins.AddRange(winners.Select(r => new AwardWin(poll.MatchId!.Value, awardType, customTitle, r.CandidateMemberId)));
                    awardOutcomes.Add(new AwardOutcome(
                        poll.Id,
                        poll.MatchId!.Value,
                        poll.TeamId,
                        question.Id,
                        awardType,
                        question.Title,
                        results.Sum(r => r.VoteCount),
                        winners.Select(r => (r.CandidateMemberId, r.VoteCount)).ToList()));
                }
                else if (question.Type == PollQuestionType.PerformanceRating)
                {
                    performanceRatings.AddRange(results
                        .Where(r => r.AverageScore.HasValue)
                        .Select(r => new PerformanceRating(poll.MatchId!.Value, poll.TeamId, r.CandidateMemberId, r.AverageScore!.Value, r.VoteCount)));
                }
            }
        }

        return new MatchReviewFacts(awardWins, performanceRatings, awardOutcomes);
    }

    internal sealed record AwardWin(Guid MatchId, MatchAwardType AwardType, string? CustomTitle, Guid MemberId);

    internal sealed record PerformanceRating(Guid MatchId, Guid TeamId, Guid MemberId, decimal AverageScore, int VoteCount);

    internal sealed record AwardOutcome(
        Guid PollId,
        Guid MatchId,
        Guid TeamId,
        Guid QuestionId,
        MatchAwardType AwardType,
        string? Title,
        int TotalVotes,
        IReadOnlyList<(Guid MemberId, int VoteCount)> Winners);
}
