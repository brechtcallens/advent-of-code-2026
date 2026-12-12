namespace AdventOfCode2026.Solutions.Day09;

using System.Data;
using System.Numerics;
using Google.OrTools.ConstraintSolver;
using Coordinate = (int Row, int Col);

public class Day09Solver : BaseDaySolver
{
    public override int Day => 9;

    private readonly Dictionary<Coordinate, char> ConnectionsToTrace = new()
    {
        { (0, 1), 'L' },
        { (0, 2), '|' },
        { (1, 2), 'F' },
        { (1, 3), '-' },
        { (2, 3), '7' },
        { (0, 3), 'J' }
    };

    private readonly Dictionary<char, long> TraceToBaseTime = new()
    {
        { 'L', 11 },
        { '|', 2 },
        { 'F', 5 },
        { '-', 3 },
        { '7', 7 },
        { 'J', 13 }
    };

    protected override string SolvePart1(string[] input, bool isExample)
    {
        var grid = input.Select(line => line.ToArray()).ToArray();

        var total = 0L;
        var changed = true;
        while (changed)
        {
            changed = false;
            for (int i = 0; i < grid.Length; i++)
            {
                for (int j = 0; j < grid[i].Length; j++)
                {
                    if (grid[i][j] == '.')
                    {
                        var connectionStates = GetConnectionStates(grid, (i, j));

                        // First potentially convert disconnects into connects.
                        if (connectionStates.Count(state => state == ConnectionState.Disconnects) == 2)
                        {
                            connectionStates = [.. connectionStates.Select(state => state == ConnectionState.Disconnects ? state : ConnectionState.Connects)];
                        }

                        // If there's two connects, we can connect them in the grid.
                        if (connectionStates.Count(state => state == ConnectionState.Connects) == 2)
                        {
                            var connects = connectionStates.Select((state, index) => state == ConnectionState.Connects ? index : -1).Where(index => index != -1).ToArray();
                            var trace = ConnectionsToTrace[(connects[0], connects[1])];
                            grid[i][j] = trace;

                            changed = true;
                        }
                    }
                }
            }
        }

        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                var trace = grid[i][j];
                if (TraceToBaseTime.TryGetValue(trace, out var baseTime))
                {
                    total += (1L + i + j * 1000) * baseTime;
                }
            }
        }

        return total.ToString();
    }

    protected override string SolvePart2(string[] input, bool isExample)
    {
        throw new NotImplementedException("Missing implementation for part 2.");
    }

    private static ConnectionState[] GetConnectionStates(char[][] grid, Coordinate coordinate)
    {
        if (grid[coordinate.Row][coordinate.Col] != '.')
        {
            throw new InvalidOperationException($"Can't get connection states for a non-empty (.) coordinate: {grid[coordinate.Row][coordinate.Col]}");
        }

        var connectionStates = new ConnectionState[4];

        Coordinate top = (coordinate.Row - 1, coordinate.Col);
        connectionStates[0] = GetConnectionState(grid, top, ['|', 'F', '7'], ['#', '-', 'L', 'J']);

        Coordinate right = (coordinate.Row, coordinate.Col + 1);
        connectionStates[1] = GetConnectionState(grid, right, ['7', '-', 'J'], ['#', '|', 'F', 'L']);

        Coordinate bottom = (coordinate.Row + 1, coordinate.Col);
        connectionStates[2] = GetConnectionState(grid, bottom, ['|', 'L', 'J'], ['#', 'F', '7', '-']);

        Coordinate left = (coordinate.Row, coordinate.Col - 1);
        connectionStates[3] = GetConnectionState(grid, left, ['F', '-', 'L'], ['#', '|', '7', 'J']);

        return connectionStates;
    }

    private static ConnectionState GetConnectionState(char[][] grid, Coordinate other, char[] connectValues, char[] disconnectValues)
    {
        if (!IsInGrid(grid, other))
        {
            return ConnectionState.Disconnects;
        }

        var otherValue = grid[other.Row][other.Col];
        if (connectValues.Contains(otherValue))
        {
            return ConnectionState.Connects;
        }
        else if (disconnectValues.Contains(otherValue))
        {
            return ConnectionState.Disconnects;
        }
        else
        {
            return ConnectionState.Unknown;
        }
    }

    private static bool IsInGrid(char[][] grid, Coordinate coordinate) =>
        0 <= coordinate.Row && coordinate.Row < grid.Length && 0 <= coordinate.Col && coordinate.Col < grid[coordinate.Row].Length;
}

enum ConnectionState
{
    Connects,
    Disconnects,
    Unknown
}
