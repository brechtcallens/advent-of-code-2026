namespace AdventOfCode2026.Solutions.Day02;

public class Day02Solver : BaseDaySolver
{
    public override int Day => 2;

    private string pattern = "roygbv";

    protected override string SolvePart1(string[] input, bool isExample)
    {
        var characters = input[0];

        var total = 0;

        char currentCharacter = 'r';
        foreach (var nextCharacter in characters)
        {
            total += CalculateDistance(currentCharacter, nextCharacter);
            currentCharacter = nextCharacter;
        }

        return total.ToString();
    }

    protected override string SolvePart2(string[] input, bool isExample)
    {
        var characters = input[0];

        var counts = characters.GroupBy(c => c)
            .ToDictionary(g => g.Key, g => g.Count());

        var total = 0;

        char currentCharacter = 'r';
        for (int i = 0; i < characters.Length; i++)
        {
            var currentIndex = pattern.IndexOf(currentCharacter);
            
            // Loop from best candidate to worst candidate until one is eligable
            var nextBestPotentialIndex = currentIndex + pattern.Length;
            while (!counts.ContainsKey(pattern[nextBestPotentialIndex % pattern.Length]) // ... there is no such character in the input
                    || counts[pattern[nextBestPotentialIndex % pattern.Length]] == 0)    // ... we've used all the characters already in previous rounds
            {
                nextBestPotentialIndex--;
            }

            var nextBestCharacter = pattern[nextBestPotentialIndex % pattern.Length];
            total += CalculateDistance(currentCharacter, nextBestCharacter);
            counts[nextBestCharacter]--;
            currentCharacter = nextBestCharacter;
        }

        return total.ToString();
    }

    private int CalculateDistance(char currentCharacter, char nextCharacter)
    {
        var currentIndex = pattern.IndexOf(currentCharacter);
        var nextIndex = pattern.IndexOf(nextCharacter);

        if (nextIndex <= currentIndex)
        {
            nextIndex += pattern.Length;
        }

        return nextIndex - currentIndex;
    }
}
