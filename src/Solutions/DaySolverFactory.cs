using AdventOfCode2026.Solutions.Day01;
using AdventOfCode2026.Solutions.Day02;
using AdventOfCode2026.Solutions.Day03;
using AdventOfCode2026.Solutions.Day04;
using AdventOfCode2026.Solutions.Day05;
using AdventOfCode2026.Solutions.Day06;
using AdventOfCode2026.Solutions.Day07;
using AdventOfCode2026.Solutions.Day08;
using AdventOfCode2026.Solutions.Day09;
using AdventOfCode2026.Solutions.Day10;
using AdventOfCode2026.Solutions.Day11;

namespace AdventOfCode2026.Solutions;

public class DaySolverFactory
{
    private static readonly IEnumerable<IDaySolver> _solvers =
    [
        new Day01Solver(),
        new Day02Solver(),
        new Day03Solver(),
        new Day04Solver(),
        new Day05Solver(),
        new Day06Solver(),
        new Day07Solver(),
        new Day08Solver(),
        new Day09Solver(),
        new Day10Solver(),
        new Day11Solver()
    ];

    private readonly Dictionary<int, IDaySolver> _solversDictionary =
        _solvers.ToDictionary(solver => solver.Day);

    public IDaySolver GetSolver(int day)
    {
        _solversDictionary.TryGetValue(day, out var solver);
        if (solver == null)
        {
            throw new ArgumentException($"No solver has been configured for day {day}.", nameof(day));
        }
        return solver;
    }

    public static IEnumerable<IDaySolver> GetAllSolvers() => _solvers;
}