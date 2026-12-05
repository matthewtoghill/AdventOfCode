namespace AdventOfCode.Y2026;

internal class Day05() : Solver(2026, 5)
{
    public override void Run()
    {
        var input = Input.ReadAll().Trim().Split(['[', ']', ' '], StringSplitOptions.RemoveEmptyEntries);
        Part1Solution = Part1(input);
        Part2Solution = Part2(input);
    }

    private static int Part1(string[] input)
    {
        HashSet<int> result = [0];

        // get all permutations of the buttons using between 0 and 3 of them
        var permutations = input.GeneratePermutationsUpTo(3).ToList();

        foreach (var permutation in permutations)
        {
            var current = 0;
            foreach (var button in permutation)
            {
                current = PressButton(current, button);
            }
            result.Add(current);
        }

        return result.Sum();
    }

    private static long Part2(string[] input)
    {
        HashSet<int> reached = [0];
        Queue<int> queue = new([0]);

        while (queue.TryDequeue(out var number))
        {
            foreach (var button in input)
            {
                var next = PressButton(number, button);

                // The microwave ignores any press that would exceed four digits.
                if (next > 9999)
                    next = number;

                if (reached.Add(next))
                    queue.Enqueue(next);
            }
        }

        return reached.Sum(x => (long)x);
    }

    private static int PressButton(int number, string button)
    {
        return button switch
        {
            ['*', ..] => number * int.Parse(button[1..]),
            ['/', ..] => number / int.Parse(button[1..]),
            "oct" => int.Parse(Convert.ToString(number, 8)),
            "bksp" => number / 10,
            _ when button.Contains("->") => ReplaceDigits(number, button),
            _ => (number * 10) + int.Parse(button)
        };
    }

    private static int ReplaceDigits(int number, string button)
    {
        var parts = button.Split("->");
        return int.Parse(number.ToString().Replace(parts[0], parts[1]));
    }
}
