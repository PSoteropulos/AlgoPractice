using System;
using System.Linq;

public class Solution
{
    public int LargestPlotArea(int[][] fertility, int threshold)
    {
        // TODO: implement
        return -1;
    }

    public static void Main(string[] args)
    {
        var sol = new Solution();

        int[][] full = Enumerable.Range(0, 200)
            .Select(_ => Enumerable.Repeat(10000, 200).ToArray()).ToArray();
        int[][] checker = Enumerable.Range(0, 5)
            .Select(r => Enumerable.Range(0, 6).Select(c => (r + c) % 2).ToArray()).ToArray();

        var tests = new (string name, int[][] grid, int threshold, int expected)[]
        {
            ("example 1", new[] { new[] { 5, 3, 1, 4 }, new[] { 4, 6, 7, 3 }, new[] { 2, 5, 8, 9 } }, 3, 6),
            ("example 2", new[] { new[] { 2, 7 }, new[] { 9, 1 } }, 10, 0),
            ("example 3", new[] { new[] { 4, 4, 4, 4, 0, 4 }, new[] { 0, 4, 4, 4, 4, 4 }, new[] { 4, 4, 4, 4, 4, 0 } }, 4, 9),
            ("extra: single cell passes", new[] { new[] { 7 } }, 7, 1),
            ("extra: single cell fails", new[] { new[] { 6 } }, 7, 0),
            ("extra: threshold 0 accepts all", new[] { new[] { 0, 0, 0 }, new[] { 0, 0, 0 } }, 0, 6),
            ("extra: checkerboard", checker, 1, 1),
            ("extra: staircase", new[] { new[] { 1, 0, 1, 1, 1 }, new[] { 1, 1, 1, 1, 0 }, new[] { 1, 1, 1, 0, 1 }, new[] { 1, 1, 0, 1, 1 } }, 1, 6),
            ("extra: 200x200 all usable", full, 10000, 40000),
        };

        foreach (var (name, grid, threshold, expected) in tests)
        {
            int got = sol.LargestPlotArea(grid, threshold);
            string status = got == expected ? "PASS" : "FAIL";
            Console.WriteLine($"{status} {name}: expected={expected} got={got}");
        }
    }
}
