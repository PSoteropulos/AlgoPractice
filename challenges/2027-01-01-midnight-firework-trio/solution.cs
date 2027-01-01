using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public long BestTrio(int m, int[] tubes, int[] cheers)
    {
        // TODO: implement
        return 0;
    }

    public static void Main(string[] args)
    {
        var sol = new Solution();
        int n = 200000;
        // Every show but the last two uses tube 0, so any trio must include both of them.
        var bigTubes = Enumerable.Range(0, n - 2).Select(i => (2 * i + 1) % 16384).Append(4096).Append(8192).ToArray();
        var bigCheers = Enumerable.Range(1, n - 2).Append(1000000000).Append(1000000000).ToArray();

        var tests = new (string name, int m, int[] tubes, int[] cheers, long expected)[]
        {
            ("example 1", 5, new[] { 7, 24, 1, 6, 8 }, new[] { 10, 9, 4, 5, 6 }, 18L),
            ("example 2: only duets fit", 4, new[] { 3, 5, 6, 8 }, new[] { 10, 20, 30, 40 }, -1L),
            ("example 3: identical masks clash", 6, new[] { 1, 2, 2, 4, 56 }, new[] { 5, 8, 8, 1, 3 }, 16L),
            ("edge: fewer than three shows", 2, new[] { 1, 2 }, new[] { 5, 6 }, -1L),
            ("edge: m = 14, answer above 32 bits", 14, new[] { 16383, 1, 8192, 8190 }, new[] { 1000000000, 1000000000, 1000000000, 1000000000 }, 3000000000L),
            ("large: 200000 shows, m = 14", 14, bigTubes, bigCheers, 2000198656L),
        };

        foreach (var (name, m, tubes, cheers, expected) in tests)
        {
            long actual = sol.BestTrio(m, (int[])tubes.Clone(), (int[])cheers.Clone());
            string status = actual == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} actual={actual}");
        }
    }
}
