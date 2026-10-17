using Shouldly;
using SquadForge.Ratings;
using Xunit;

namespace SquadForge.Ratings;

public class CumulativeAverageSkillRatingStrategyTests
{
    private readonly CumulativeAverageSkillRatingStrategy _strategy = new();

    [Fact]
    public void The_first_poll_sets_the_rating()
    {
        _strategy.Aggregate(null, new SkillRatingValue(7.333m, 3)).ShouldBe(new SkillRatingValue(7.33m, 3));
    }

    [Fact]
    public void Later_polls_are_weighted_by_vote_count()
    {
        var current = new SkillRatingValue(8m, 6);

        var result = _strategy.Aggregate(current, new SkillRatingValue(5m, 2));

        // (8 * 6 + 5 * 2) / 8 = 7.25
        result.ShouldBe(new SkillRatingValue(7.25m, 8));
    }
}
