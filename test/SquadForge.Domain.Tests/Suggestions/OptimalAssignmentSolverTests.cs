using Shouldly;
using SquadForge.Suggestions;
using Xunit;

namespace SquadForge.Suggestions;

public class OptimalAssignmentSolverTests
{
    [Fact]
    public void Finds_the_best_total_where_a_greedy_pick_would_not()
    {
        // Greedy takes slot0 <- player0 (10) and leaves slot1 <- player1 (1): total 11.
        // The optimum is slot0 <- player1 (9) + slot1 <- player0 (8): total 17.
        var scores = new double[,]
        {
            { 10, 9 },
            { 8, 1 }
        };

        OptimalAssignmentSolver.Maximize(scores).ShouldBe([1, 0]);
    }

    [Fact]
    public void Leaves_slots_empty_when_there_are_fewer_players()
    {
        var scores = new double[,]
        {
            { 5 },
            { 9 },
            { 1 }
        };

        OptimalAssignmentSolver.Maximize(scores).ShouldBe([-1, 0, -1]);
    }

    [Fact]
    public void Picks_the_best_players_when_there_are_more_players_than_slots()
    {
        var scores = new double[,]
        {
            { 1, 7, 3, 9 }
        };

        OptimalAssignmentSolver.Maximize(scores).ShouldBe([3]);
    }
}
