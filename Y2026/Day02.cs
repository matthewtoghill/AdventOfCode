namespace AdventOfCode.Y2026;

internal class Day02() : Solver(2026, 2)
{
    public override void Run()
    {
        var input = Input.ReadAll().Trim().ToArray();
        Part1Solution = Solve(input);
        Part2Solution = Solve([.. input.OrderBy("rvbgyo".IndexOf)]);
    }

    private static int Solve(char[] input)
    {
        const string sequence = "roygbv";
        var distance = 0;
        var previous = 0;

        foreach (var c in input)
        {
            var index = sequence.IndexOf(c);
            distance += ((index - previous + 5) % 6) + 1;
            previous = index;
        }

        return distance;
    }
}
