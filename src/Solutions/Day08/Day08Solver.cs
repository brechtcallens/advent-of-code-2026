using System.Text;

namespace AdventOfCode2026.Solutions.Day08;

public class Day08Solver : BaseDaySolver
{
    public override int Day => 8;

    protected override string SolvePart1(string[] input, bool isExample)
    {
        var seed = input[0].Split(' ')[1];
        var passwordStart = int.Parse(input[1].Split(' ')[2]);
        var passwordLength = int.Parse(input[2].Split(' ')[2]);

        var str = new List<char>(seed);
        var step = 0;
        while (str.Count < passwordStart + passwordLength + 1)
        {
            var add = str.Slice(step, step + 1).ToArray().Reverse();
            str.AddRange(add);
            step++;
        }
        var solution = str.Slice(passwordStart - 1, passwordLength);

        return $"{string.Join("", solution)},{passwordStart},{passwordLength}";
    }

    protected override string SolvePart2(string[] input, bool isExample)
    {
        throw new NotImplementedException("Missing implementation for part 2.");
    }
}
