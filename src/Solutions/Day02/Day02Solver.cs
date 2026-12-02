namespace AdventOfCode2026.Solutions.Day02;

public class Day02Solver : BaseDaySolver
{
    public override int Day => 2;

    protected override string SolvePart1(string[] input, bool isExample)
    {
        var pattern = "roygbv";
        var characters = input[0];

        var total = 0;

        char currentCharacter = 'r';
        foreach (var nextCharacter in characters)
        {
            var currentIndex = pattern.IndexOf(currentCharacter);
            var nextIndex = pattern.IndexOf(nextCharacter);

            if (nextIndex <= currentIndex)
            {
                nextIndex += pattern.Length;
            }

            total += nextIndex - currentIndex;
            currentCharacter = nextCharacter;
        }

        return total.ToString();
    }

    protected override string SolvePart2(string[] input, bool isExample)
    {
        throw new NotImplementedException("Missing implementation for part 2.");
    }
}
