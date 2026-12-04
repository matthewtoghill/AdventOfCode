namespace AdventOfCode.Y2026;

internal class Day03() : GridSolver(2026, 3)
{
    public override void Run()
    {
        Part1Solution = Part1();
        Part2Solution = Part2();
    }

    private int Part1()
    {
        var result = 0;

        for (var y1 = 0; y1 < Grid.Length; y1++)
        {
            for (var x1 = 0; x1 < Grid[y1].Length; x1++)
            {
                if (Grid[y1][x1] != '#')
                    continue;

                // The largest possible square side length from this top-left corner.
                var maxSide = Math.Min(Grid.Length - y1, Grid[y1].Length - x1) - 1;

                for (var side = 1; side <= maxSide; side++)
                {
                    var y2 = y1 + side;
                    var x2 = x1 + side;

                    if (Grid[y1][x2] == '#' && Grid[y2][x1] == '#' && Grid[y2][x2] == '#')
                    {
                        result++;
                    }
                }
            }
        }

        return result;
    }

    private int Part2()
    {
        var treeList = GridMap.Where(x => x.Value == '#').Select(x => x.Key).ToList();
        var trees = treeList.ToHashSet();
        var result = 0;
        int[] signs = [1, -1];

        for (var i = 0; i < treeList.Count; i++)
        {
            for (var j = i + 1; j < treeList.Count; j++)
            {
                var c1 = treeList[i];
                var c2 = treeList[j];

                var dx = c2.X - c1.X;
                var dy = c2.Y - c1.Y;

                foreach (var sign in signs)
                {
                    var px = dy * sign;
                    var py = -dx * sign;

                    if (trees.Contains(c1 + (px, py)) && trees.Contains(c2 + (px, py)))
                        result++;
                }
            }
        }

        // Each square is counted 4 times, once for each side.
        return result / 4;
    }
}
