namespace AdventOfCode.Y2026;

internal class Day01() : Solver(2026, 1)
{
    public override void Run()
    {
        var sortedIds = Input.ReadAllLinesTo<int>().GetFrequencies().OrderByDescending(x => x.Value);
        Part1Solution = sortedIds.Take(3).Product(x => x.Key);
        Part2Solution = sortedIds.TakeLast(3).Product(x => x.Key);
    }
}
