namespace AdventOfCode2026.Solutions.Day06;

public class Day06Solver : BaseDaySolver
{
    public override int Day => 6;

    protected override string SolvePart1(string[] input, bool isExample)
    {
        var mapping = ParseInputAsMapping(input);

        var gridSize = (int)Math.Sqrt(mapping.Keys.Count);
        var grid = new int[gridSize, gridSize];

        for (int i = 0; i < gridSize; i++)
        {
            for (int j = 0; j < gridSize; j++)
            {
                var firstOrLastRow = i == 0 || i == gridSize - 1;
                var firstOrLastColumn = j == 0 || j == gridSize - 1;

                var neighoursCount =
                    firstOrLastRow && firstOrLastColumn ? 2 : // 1. Corner piece
                    firstOrLastRow || firstOrLastColumn ? 3 : // 2. Side piece
                    4;                                        // 3. Middle piece

                var left = GetElementAt(grid, gridSize, i, j - 1);
                var top = GetElementAt(grid, gridSize, i - 1, j);
                var next = mapping.Keys.First(element =>
                    (left == -1 || mapping[element].Contains(left)) &&
                    (top == -1 || mapping[element].Contains(top)) &&
                    mapping[element].Count == neighoursCount);
                mapping.Remove(next);
                grid[i, j] = next;
            }
        }

        return grid[gridSize / 2, gridSize / 2].ToString();
    }

    protected override string SolvePart2(string[] input, bool isExample)
    {
        throw new NotImplementedException("Missing implementation for part 2.");
    }

    private static Dictionary<int, List<int>> ParseInputAsMapping(string[] input)
    {
        var mapping = new Dictionary<int, List<int>>();
        foreach (var line in input)
        {
            var parts = line.Split('-');
            var left = int.Parse(parts[0]);
            var rightParts = parts[1].Split(",").Select(int.Parse);
            foreach (var right in rightParts)
            {
                if (!mapping.ContainsKey(left)) mapping.Add(left, new List<int>());
                mapping[left].Add(right);

                if (!mapping.ContainsKey(right)) mapping.Add(right, new List<int>());
                mapping[right].Add(left);
            }
        }
        return mapping;
    }

    private static int GetElementAt(int[,] grid, int gridSize, int i, int j) => 
        i < 0 || i >= gridSize || j < 0 || j >= gridSize ? -1 : grid[i, j];
}
