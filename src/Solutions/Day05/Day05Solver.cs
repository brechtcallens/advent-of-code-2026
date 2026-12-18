using System.Security;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode2026.Solutions.Day05;

public partial class Day05Solver : BaseDaySolver
{
    public override int Day => 5;

    [GeneratedRegex(@"\[([0-9]*)\]")]
    private static partial Regex AppendInstructionRegex();

    [GeneratedRegex(@"\[(\*[0-9]*)\]")]
    private static partial Regex MultiplyInstructionRegex();

    [GeneratedRegex(@"\[(\/[0-9]*)\]")]
    private static partial Regex DivideInstructionRegex();

    [GeneratedRegex(@"\[([0-9]*\-\>[0-9]*)\]")]
    private static partial Regex ReplaceInstructionRegex();

    [GeneratedRegex(@"\[(oct)\]")]
    private static partial Regex OctalInstructionRegex();

    [GeneratedRegex(@"\[(bksp)\]")]
    private static partial Regex BackspaceInstructionRegex();

    protected override string SolvePart1(string[] input, bool isExample)
    {
        var instructions = ParseInstructions(input[0]);

        var visitedNumbers = new HashSet<int>();

        var currentNumbers = new Queue<int>([0]);
        var nextNumbers = new Queue<int>();

        for (int i = 0; i < 3; i++)
        {
            while (currentNumbers.Count > 0)
            {
                var number = currentNumbers.Dequeue();
                foreach (var instruction in instructions)
                {
                    var newNumber = instruction(number);
                    var newlyAdded = visitedNumbers.Add(newNumber);
                    if (newlyAdded) nextNumbers.Enqueue(newNumber);
                }
            }
            (currentNumbers, nextNumbers) = (nextNumbers, currentNumbers);
        }

        return visitedNumbers.ToList().Sum().ToString();
    }

    protected override string SolvePart2(string[] input, bool isExample)
    {
        var instructions = ParseInstructions(input[0]);

        var visitedNumbers = new HashSet<int>([0]);

        var numbers = new Queue<int>([0]);
        while (numbers.Count > 0)
        {
            var number = numbers.Dequeue();
            foreach (var instruction in instructions)
            {
                var newNumber = instruction(number);
                if (newNumber >= 10000) continue;

                var newlyAdded = visitedNumbers.Add(newNumber);
                if (newlyAdded) numbers.Enqueue(newNumber);
            }
        }

        return visitedNumbers.ToList().Sum().ToString();
    }

    private IEnumerable<Func<int, int>> ParseInstructions(string input)
    {
        var instructionPairs = new List<(MatchCollection Matches, Func<string, Func<int, int>> CreateInstruction)>()
        {
            (AppendInstructionRegex().Matches(input), CreateAppendInstruction),
            (MultiplyInstructionRegex().Matches(input), CreateMultiplyInstruction),
            (DivideInstructionRegex().Matches(input), CreateDivideInstruction),
            (ReplaceInstructionRegex().Matches(input), CreateReplaceInstruction),
            (OctalInstructionRegex().Matches(input), CreateOctalInstruction),
            (BackspaceInstructionRegex().Matches(input), CreateBackspaceInstruction),
        };

        return [.. instructionPairs.SelectMany(pair => pair.Matches.Select(match => pair.CreateInstruction(match.Groups[1].Value)))];
    }

    private Func<int, int> CreateAppendInstruction(string instruction)
    {
        var appendNumber = int.Parse(instruction);
        return (number) => number == 0 ? appendNumber : number * 10 + appendNumber;
    }

    private Func<int, int> CreateMultiplyInstruction(string instruction)
    {
        var multiplyNumber = int.Parse(instruction[1..]);
        return (number) => number * multiplyNumber;
    }

    private Func<int, int> CreateDivideInstruction(string instruction)
    {
        var divideNumber = int.Parse(instruction[1..]);
        return (number) => number / divideNumber;
    }

    private Func<int, int> CreateReplaceInstruction(string instruction)
    {
        var parts = instruction.Split("->");
        var (from, to) = (parts[0][0], parts[1][0]);
        return (number) =>
        {
            var sb = new StringBuilder();
            foreach (var character in number.ToString())
            {
                sb.Append(character == from ? to : character);
            }
            return int.Parse(sb.ToString());
        };
    }

    private Func<int, int> CreateOctalInstruction(string instruction)
    {
        return (number) => int.Parse(Convert.ToString(number, 8));
    }

    private Func<int, int> CreateBackspaceInstruction(string instruction)
    {
        return (number) => number / 10;
    }
}
