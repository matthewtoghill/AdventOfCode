namespace AdventOfCode.Y2026;

internal class Day04() : Solver(2026, 4)
{
    public override void Run()
    {
        var input = Input.ReadAllLines();
        Part1Solution = input.Sum(line => MinimumInstructions(line));
        Part2Solution = MinimumInstructions(string.Concat(input));
    }

    private static int MinimumInstructions(ReadOnlySpan<char> barcode)
    {
        var pattern = new char[barcode.Length];

        for (var length = 1; length <= barcode.Length; length++)
        {
            if (CanUsePattern(barcode, pattern.AsSpan(0, length)))
            {
                return length;
            }
        }

        return barcode.Length;
    }

    private static bool CanUsePattern(ReadOnlySpan<char> barcode, Span<char> pattern)
    {
        pattern.Fill('?');

        for (var i = 0; i < barcode.Length; i++)
        {
            var required = barcode[i];

            if (required == '?')
            {
                continue;
            }

            var instructionIndex = i % pattern.Length;
            var assigned = pattern[instructionIndex];

            if (assigned == '?')
            {
                pattern[instructionIndex] = required;
            }
            else if (assigned != required)
            {
                return false;
            }
        }

        return true;
    }
}
