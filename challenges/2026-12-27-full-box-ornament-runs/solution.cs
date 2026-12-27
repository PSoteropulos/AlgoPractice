using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public long CountCleanRuns(int[] designs, int k)
    {
        // TODO: implement
        return -1;
    }

    public static void Main(string[] args)
    {
        var sol = new Solution();
        int n = 200000;
        int half = n / 2;
        var oneDesign = Enumerable.Repeat(5, n).ToArray();
        var manyDesigns = Enumerable.Range(0, n).Select(i => i % half + 1).ToArray();

        var tests = new (string name, int[] designs, int k, long expected)[]
        {
            ("example 1", new[] { 4, 4, 7, 7, 4, 4 }, 2, 7L),
            ("example 2", new[] { 1, 2, 1, 2, 2, 1, 1 }, 3, 2L),
            ("example 3: one design never fills a box", new[] { 6, 1, 6, 1, 6 }, 3, 0L),
            ("edge: k = 1, every run is clean", new[] { 9, 1000000000, 9 }, 1, 6L),
            ("edge: 1 ^ 2 ^ 3 == 0 but nothing pairs up", new[] { 1, 2, 3 }, 2, 0L),
            ("large: one design, answer above 32 bits", oneDesign, 2, 10000000000L),
            ("large: 100000 designs, each twice", manyDesigns, 2, 1L),
        };

        foreach (var (name, designs, k, expected) in tests)
        {
            long actual = sol.CountCleanRuns((int[])designs.Clone(), k);
            string status = actual == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} actual={actual}");
        }
    }
}
