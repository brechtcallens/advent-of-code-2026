using System.Dynamic;

namespace AdventOfCode2026.Solutions.Day04;

public class Day04Solver : BaseDaySolver
{
    public override int Day => 4;

    protected override string SolvePart1(string[] input, bool isExample)
    {
        var total = 0;
        foreach (var line in input)
        {
            var count = 1;
            while (!TryInstructions(count, line))
            {
                count++;
            }
            total += count;
        }
        return total.ToString();
    }

    protected override string SolvePart2(string[] input, bool isExample)
    {
        var line = string.Join(null, input);
        var count = 1;
        while (!TryInstructions(count, line))
        {
            count++;
        }
        return count.ToString();
    }

    private static bool TryInstructions(int count, string input)
    {
        var instructions = Enumerable.Repeat('?', count).ToList();
        for (int i = 0; i < input.Length; i++)
        {
            var currentInstructionIndex = i % instructions.Count;
            var currentInstruction = instructions[currentInstructionIndex];

            // Option 1: We still haven't decided which instruction we will choose, but the input forces us to choose.
            if (currentInstruction == '?' && input[i] != '?')
            {
                instructions[currentInstructionIndex] = input[i];
            }
            // Option 2: We have chosen an instruction and the input contains an instruction, fail if they don't match.
            else if (currentInstruction != '?' && input[i] != '?' && currentInstruction != input[i])
            {
                return false;
            }
        }
        return true;
    }
}
