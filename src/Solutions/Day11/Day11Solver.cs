namespace AdventOfCode2026.Solutions.Day11;

public class Day11Solver : BaseDaySolver
{
    public override int Day => 11;

    protected override string SolvePart1(string[] input, bool isExample)
    {
        var instructions = input.Select(line => line.Split(' '))
            .Select(parts =>
            {
                var (baseValue, valueOperation) = parts[3] == "+" ?
                    (long.Parse(parts[4]), ValueOperation.Add) :
                    (long.Parse(parts[2]), ValueOperation.Remove);
                var instruction = new Instruction(baseValue, valueOperation);
                if (parts.Length > 5)
                {
                    instruction.compareOperation = parts[7] == "<" ? CompareOperation.Smaller : CompareOperation.Greater;
                    instruction.compareValue = long.Parse(parts[8]);
                }
                return instruction;
            });

        return instructions.Aggregate(2026L, (acc, instruction) => instruction.Apply(acc), result => result.ToString());
    }

    protected override string SolvePart2(string[] input, bool isExample)
    {
        throw new NotImplementedException("Missing implementation for part 2.");
    }
}

struct Instruction(long baseValue, ValueOperation valueOperation, CompareOperation compareOperation = CompareOperation.None, long compareValue = -1L)
{
    public long baseValue = baseValue;
    public ValueOperation valueOperation = valueOperation;
    public long compareValue = compareValue;
    public CompareOperation compareOperation = compareOperation;

    public readonly long Apply(long otherValue)
    {
        if (compareOperation == CompareOperation.None
            || (compareOperation == CompareOperation.Smaller && otherValue < compareValue)
            || (compareOperation == CompareOperation.Greater && otherValue > compareValue))
        {
            return valueOperation == ValueOperation.Add ? baseValue + otherValue : baseValue - otherValue;
        }
        return otherValue;
    }
}

enum ValueOperation
{
    Add,
    Remove
}

enum CompareOperation
{
    None,
    Smaller,
    Greater,
}