namespace AdventOfCode2026.Solutions.Day01;

public class Day01Solver : BaseDaySolver
{
    public override int Day => 1;

    protected override string SolvePart1(string[] input, bool isExample)
    {
        var mapping = new Dictionary<string, long>();
        foreach (var id in input)
        {
            if (mapping.ContainsKey(id))
            {
                mapping[id]++;
            }
            else
            {
                mapping[id] = 1;
            }
        }
        
        var maxes = new List<long>();
        for (int i = 0; i < 3; i++)
        {
            var currentMaxPair = mapping.Aggregate((x, y) => x.Value > y.Value ? x : y);
            maxes.Add(long.Parse(currentMaxPair.Key));
            mapping.Remove(currentMaxPair.Key);
        }
        return maxes.Aggregate((x, y) => x * y).ToString();
    }

    protected override string SolvePart2(string[] input, bool isExample)
    {
        throw new NotImplementedException();
    }
}
