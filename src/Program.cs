using AdventOfCode2026.Solutions;
using System.CommandLine;

// Command: ./AdventOfCode2026
RootCommand rootCommand = [];

// Command: ./AdventOfCode2026 solve
Command solveCommand = new("solve", "Solve the advent of code puzzle for a specific day.");
rootCommand.Subcommands.Add(solveCommand);

// Command: ./AdventOfCode2026 solve <day>
Argument<int> dayArgument = new("day")
{
    Description = "Day of the puzzle to solve (e.g. 5)",
    Arity = ArgumentArity.ZeroOrOne
};
solveCommand.Arguments.Add(dayArgument);

// Command: ./AdventOfCode2026 solve <day> --part <part>
Option<DayPart> partOption = new("--part", "-p")
{
    Description = "Part of the puzzle to solve (defaults to both parts)",
    CustomParser = result =>
        result.Tokens[0].Value switch
        {
            "1" => DayPart.Part1,
            "2" => DayPart.Part2,
            _ => DayPart.Both
        }
};
partOption.AcceptOnlyFromAmong("1", "2", "both");
solveCommand.Options.Add(partOption);

// Command: ./AdventOfCode2026 solve <day> --example
Option<bool> exampleOption = new("--example", "-e")
{
    Description = "Solve example input instead of actual input",
    DefaultValueFactory = _ => false,
};
solveCommand.Options.Add(exampleOption);

// Command: ./AdventOfCode2026 solve --all
Option<bool> allOption = new("--all", "-a")
{
    Description = "Solve all the puzzles (instead of providing a <day> argument)",
    DefaultValueFactory = _ => false,
};
solveCommand.Options.Add(allOption);

// Action for the solve command
solveCommand.Validators.Add(parseResult =>
{
    var allProvided = parseResult.GetValue(allOption);
    var dayProvided = parseResult.GetResult(dayArgument)?.Tokens.Count > 0;

    if (!allProvided && !dayProvided)
    {
        parseResult.AddError("Specify a day or use --all.");
    }

    if (allProvided && dayProvided)
    {
        parseResult.AddError("Cannot specify both a day and --all.");
    }
});
solveCommand.SetAction(parseResult =>
{
    var all = parseResult.GetValue(allOption);
    var solveExample = parseResult.GetValue(exampleOption);

    if (all)
    {
        var daySolvers = DaySolverFactory.GetAllSolvers();
        foreach (var daySolver in daySolvers)
        {
            daySolver.Solve(DayPart.Both, solveExample);
        }
    }
    else
    {
        var day = parseResult.GetRequiredValue(dayArgument);
        var part = parseResult.GetValue(partOption);
        new DaySolverFactory().GetSolver(day)?.Solve(part, solveExample);
    }
});

// Go!
rootCommand.Parse(args).Invoke();
