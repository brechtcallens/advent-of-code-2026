using System.Collections.Generic;

namespace AdventOfCode2026.Solutions.Day10;

using Point = (int Row, int Col);

public class Day10Solver : BaseDaySolver
{
    public override int Day => 10;

    private readonly Point[] directions = [(0, 1), (1, 0), (0, -1), (-1, 0)];

    protected override string SolvePart1(string[] input, bool isExample)
    {
        var grids = new List<List<string>> { new List<string>() };
        foreach (var line in input)
        {
            if (line.Trim().Length == 0)
            {
                grids.Add([]);
            }
            grids.Last().Add(line);
        }

        return grids
            .Select(grid => SolveGrid(grid.ToArray()))
            .Aggregate(1L, (partialResult1, partialResult2) => partialResult1 * partialResult2, result => result.ToString());
    }

    private long SolveGrid(string[] input)
    {
        var grid = input.Select(line => line.ToArray()).ToArray();

        var robots = new List<Point>();
        var shelters = new HashSet<Point>();
        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                switch (grid[i][j])
                {
                    case '@':
                        robots.Add((i, j));
                        break;
                    case 'S':
                        shelters.Add((i, j));
                        break;
                }
            }
        }

        return robots.Sum(robot => SolveRobot(grid, robot, shelters));
    }

    private long SolveRobot(char[][] grid, Point robot, HashSet<Point> shelters)
    {
        var current = robot;
        var cost = 0L;
        var visited = new HashSet<Point>();
        var moves = new PriorityQueue<Point, long>();
        moves.Enqueue(current, cost);

        while (!shelters.Contains(current))
        {
            moves.TryDequeue(out current, out cost);
            if (!visited.Contains(current))
            {
                moves.EnqueueRange(GetNextMoves(grid, current, cost + 1));
                visited.Add(current);
            }
        }

        return cost;
    }

    private IEnumerable<(Point, long)> GetNextMoves(char[][] grid, Point current, long cost)
    {
        return directions
            .Select<Point, Point>(direction => (current.Row + direction.Row, current.Col + direction.Col))
            .Where(point => 0 <= point.Row && point.Row < grid.Length && 0 <= point.Col && point.Col < grid[point.Row].Length)
            .Where(point => grid[point.Row][point.Col] == '.' || grid[point.Row][point.Col] == 'S')
            .Select(point => (point, cost));
    }

    protected override string SolvePart2(string[] input, bool isExample)
    {
        throw new NotImplementedException("Missing implementation for part 2.");
    }
}
