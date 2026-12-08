using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public int MinWalkDistance(int[] positions, int[] types, int[] need)
    {
        // TODO: implement
        return 0;
    }

    public static void Main(string[] args)
    {
        var sol = new Solution();
        const int N = 100000;
        int[] evenlySpaced = Enumerable.Range(0, N).Select(i => i * 10).ToArray();
        int[] alternatingKinds = Enumerable.Range(0, N).Select(i => i % 2).ToArray();
        int[] wideSpaced = Enumerable.Range(0, N).Select(i => i * 10000).ToArray();
        int[] cyclingKinds = Enumerable.Range(0, N).Select(i => i % 3).ToArray();

        var tests = new (string name, int[] positions, int[] types, int[] need, int expected)[]
        {
            ("example 1", new[] { 1, 3, 4, 8, 10, 11 }, new[] { 0, 1, 0, 2, 1, 2 }, new[] { 1, 1, 1 }, 5),
            ("example 2: duplicate positions, counts of 2", new[] { 0, 2, 2, 5, 6, 9, 12 }, new[] { 1, 0, 1, 1, 0, 0, 1 }, new[] { 2, 2 }, 4),
            ("example 3: not enough kind-1 stalls", new[] { 5, 7, 9 }, new[] { 0, 0, 1 }, new[] { 1, 2 }, -1),
            ("extra: empty shopping list", new[] { 3, 8 }, new[] { 0, 1 }, new[] { 0, 0 }, 0),
            ("extra: everything at one mile marker", new[] { 4, 4, 4 }, new[] { 2, 0, 1 }, new[] { 1, 1, 1 }, 0),
            ("extra: kind with need 0 is ignored", new[] { 0, 10, 20, 21 }, new[] { 2, 0, 1, 0 }, new[] { 1, 1, 0 }, 1),
            ("extra: 100000 stalls, need every stall", evenlySpaced, alternatingKinds, new[] { N / 2, N / 2 }, 999990),
            ("extra: 100000 stalls, three kinds cycling", wideSpaced, cyclingKinds, new[] { 1, 1, 1 }, 20000),
        };

        foreach (var (name, positions, types, need, expected) in tests)
        {
            int got = sol.MinWalkDistance((int[])positions.Clone(), (int[])types.Clone(), (int[])need.Clone());
            string status = got == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} actual={got}");
        }
    }
}
