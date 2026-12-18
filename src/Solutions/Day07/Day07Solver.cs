using System.Runtime.CompilerServices;

namespace AdventOfCode2026.Solutions.Day07;

public class Day07Solver : BaseDaySolver
{
    public override int Day => 7;

    protected override string SolvePart1(string[] input, bool isExample)
    {
        var positions = new Dictionary<string, (int Row, int Col)>();
        var diffPositions = new Dictionary<string, ((int Row, int Col) Diff, string FromPosition)>();
        var betweenPositions = new Dictionary<string, (string Position1, string Position2)>();

        foreach (var line in input)
        {
            var parts = line.Split(' ');

            if (line.Contains("is at"))
            {
                var position = parts[0];
                var coordinate = ParseCoordinate(parts[3]);

                positions[position] = coordinate;
            }
            else if (line.Contains("from"))
            {
                var position = parts[0];
                var diffCoordinate = ParseCoordinate(parts[2]);
                var fromPosition = parts[4];

                diffPositions[position] = (diffCoordinate, fromPosition);
            }
            else if (line.Contains("is between"))
            {
                var position = parts[0];
                var position1 = parts[3];
                var position2 = parts[5];

                betweenPositions[position] = (position1, position2);
            }
            else
            {
                throw new InvalidOperationException($"Invalid operation: {line}");
            }
        }

        var (Row, Col) = FindCoordinateRecursively("SHOVEL", positions, diffPositions, betweenPositions);
        return $"{Row},{Col}";
    }

    protected override string SolvePart2(string[] input, bool isExample)
    {
        throw new NotImplementedException("Missing implementation for part 2.");
    }

    private static (int Row, int Col) FindCoordinateRecursively(string position,
        Dictionary<string, (int Row, int Col)> positions,
        Dictionary<string, ((int Row, int Col) Diff, string FromPosition)> diffPositions,
        Dictionary<string, (string Position1, string Position2)> betweenPositions)
    {
        if (positions.TryGetValue(position, out var positionsValue))
        {
            Console.WriteLine($"{position} is at {positionsValue}");
            return positionsValue;
        }
        else if (diffPositions.TryGetValue(position, out var diffPositionsValue))
        {
            var fromCoordinate = FindCoordinateRecursively(diffPositionsValue.FromPosition, positions, diffPositions, betweenPositions);
            var coordinate = (fromCoordinate.Row + diffPositionsValue.Diff.Row, fromCoordinate.Col + diffPositionsValue.Diff.Col);
            Console.WriteLine($"{position} is at {coordinate} (diff)");
            positions[position] = coordinate;
            return coordinate;
        }
        else if (betweenPositions.TryGetValue(position, out var betweenPositionsValue))
        {
            var position1Coordinate = FindCoordinateRecursively(betweenPositionsValue.Position1, positions, diffPositions, betweenPositions);
            var position2Coordinate = FindCoordinateRecursively(betweenPositionsValue.Position2, positions, diffPositions, betweenPositions);
            var rowDiff = (position2Coordinate.Row + position1Coordinate.Row) / 2;
            var colDiff = (position2Coordinate.Col + position1Coordinate.Col) / 2;
            var coordinate = (rowDiff, colDiff);
            Console.WriteLine($"{position} is at {coordinate} (between)");
            positions[position] = coordinate;
            return coordinate;
        }
        throw new InvalidOperationException("Should really not end up here!");
    }

    private static (int Row, int Col) ParseCoordinate(string input)
    {
        var coordinateParts = input.Split(',').Select(int.Parse).ToArray();
        return (coordinateParts[0], coordinateParts[1]);
    }
}
