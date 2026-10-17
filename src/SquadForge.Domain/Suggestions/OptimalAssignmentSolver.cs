using System;

namespace SquadForge.Suggestions;

/// <summary>
/// Hungarian (Kuhn-Munkres) algorithm: assigns each row to a distinct column so the total score is maximal.
/// Greedy "best player first" picks can strand a squad (the best striker is also the only keeper);
/// this finds the globally best line-up in O(n^3), trivial for squad sizes.
/// </summary>
public static class OptimalAssignmentSolver
{
    /// <param name="scores">scores[row, column]; rows are slots, columns are players.</param>
    /// <returns>For every row the assigned column index, or -1 when there are fewer columns than rows.</returns>
    public static int[] Maximize(double[,] scores)
    {
        var rowCount = scores.GetLength(0);
        var columnCount = scores.GetLength(1);
        if (rowCount == 0)
        {
            return [];
        }

        // Pad with dummy columns (score 0) so every row can be matched; dummy matches mean "no player".
        var size = Math.Max(rowCount, columnCount);
        var maxScore = 0d;
        foreach (var score in scores)
        {
            maxScore = Math.Max(maxScore, score);
        }

        // Convert to a minimisation problem on a square, 1-indexed cost matrix.
        var cost = new double[size + 1, size + 1];
        for (var row = 1; row <= size; row++)
        {
            for (var column = 1; column <= size; column++)
            {
                var isReal = row <= rowCount && column <= columnCount;
                cost[row, column] = isReal ? maxScore - scores[row - 1, column - 1] : maxScore;
            }
        }

        var rowPotential = new double[size + 1];
        var columnPotential = new double[size + 1];
        var columnOwner = new int[size + 1];
        var previousColumn = new int[size + 1];

        for (var row = 1; row <= size; row++)
        {
            columnOwner[0] = row;
            var currentColumn = 0;
            var minSlack = new double[size + 1];
            var visited = new bool[size + 1];
            Array.Fill(minSlack, double.PositiveInfinity);

            do
            {
                visited[currentColumn] = true;
                var ownerRow = columnOwner[currentColumn];
                var delta = double.PositiveInfinity;
                var nextColumn = 0;

                for (var column = 1; column <= size; column++)
                {
                    if (visited[column])
                    {
                        continue;
                    }

                    var slack = cost[ownerRow, column] - rowPotential[ownerRow] - columnPotential[column];
                    if (slack < minSlack[column])
                    {
                        minSlack[column] = slack;
                        previousColumn[column] = currentColumn;
                    }

                    if (minSlack[column] < delta)
                    {
                        delta = minSlack[column];
                        nextColumn = column;
                    }
                }

                for (var column = 0; column <= size; column++)
                {
                    if (visited[column])
                    {
                        rowPotential[columnOwner[column]] += delta;
                        columnPotential[column] -= delta;
                    }
                    else
                    {
                        minSlack[column] -= delta;
                    }
                }

                currentColumn = nextColumn;
            } while (columnOwner[currentColumn] != 0);

            do
            {
                var column = previousColumn[currentColumn];
                columnOwner[currentColumn] = columnOwner[column];
                currentColumn = column;
            } while (currentColumn != 0);
        }

        var assignment = new int[rowCount];
        Array.Fill(assignment, -1);
        for (var column = 1; column <= size; column++)
        {
            var row = columnOwner[column];
            if (row >= 1 && row <= rowCount && column <= columnCount)
            {
                assignment[row - 1] = column - 1;
            }
        }

        return assignment;
    }
}
