using System;
using System.Linq;
using Shouldly;
using SquadForge.Entities.Polls;
using SquadForge.Enums;
using SquadForge.Models.Polls;
using SquadForge.Tallying;
using Volo.Abp.Guids;
using Xunit;

namespace SquadForge.Tallying;

public class PollTallyServiceTests
{
    private static readonly Guid Kerem = Guid.NewGuid();
    private static readonly Guid Arda = Guid.NewGuid();
    private static readonly Guid Ugurcan = Guid.NewGuid();

    private readonly PollTallyService _service = new([new AwardTallyStrategy(), new ScoreTallyStrategy()]);

    private static Poll CreatePoll()
    {
        var model = new PollCreateModel(
            "Maç sonu",
            null,
            TestData.Now.AddDays(1),
            [Kerem, Arda, Ugurcan],
            [
                new PollQuestionModel(PollQuestionType.Award, null, null, MatchAwardType.ManOfTheMatch),
                new PollQuestionModel(PollQuestionType.PerformanceRating, null, null, null)
            ],
            false);

        return new Poll(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), PollPurpose.MatchReview, model, SimpleGuidGenerator.Instance);
    }

    [Fact]
    public void Most_votes_wins_an_award_and_ties_share_it()
    {
        var poll = CreatePoll();
        var award = poll.Questions.Single(q => q.Type == PollQuestionType.Award).Id;

        var outcomes = _service.Tally(poll,
        [
            new PollAnswerTally(award, Kerem, 3, 0),
            new PollAnswerTally(award, Arda, 3, 0),
            new PollAnswerTally(award, Ugurcan, 1, 0)
        ]);

        outcomes.Where(o => o.IsWinner).Select(o => o.CandidateMemberId).ShouldBe([Kerem, Arda], ignoreOrder: true);
        outcomes.Single(o => o.CandidateMemberId == Ugurcan).Rank.ShouldBe(2);
    }

    [Fact]
    public void Ratings_are_ranked_by_average_score()
    {
        var poll = CreatePoll();
        var rating = poll.Questions.Single(q => q.Type == PollQuestionType.PerformanceRating).Id;

        var outcomes = _service.Tally(poll,
        [
            new PollAnswerTally(rating, Kerem, 4, 34),
            new PollAnswerTally(rating, Arda, 2, 18)
        ]);

        var best = outcomes.Single(o => o.IsWinner);
        best.CandidateMemberId.ShouldBe(Arda);
        best.AverageScore.ShouldBe(9m);
        outcomes.Single(o => o.CandidateMemberId == Kerem).AverageScore.ShouldBe(8.5m);
    }
}
