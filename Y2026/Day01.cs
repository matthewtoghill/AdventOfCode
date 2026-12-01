namespace AdventOfCode.Y2026;

internal class Day01() : Solver(2026, 1)
{
    public override void Run()
    {
        var input = Input.ReadAllLinesTo<int>().GetFrequencies();
        Part1Solution = input.OrderByDescending(x => x.Value).Take(3).Product(x => x.Key);
        Part2Solution = input.OrderBy(x => x.Value).Take(3).Product(x => x.Key);
    }
}
