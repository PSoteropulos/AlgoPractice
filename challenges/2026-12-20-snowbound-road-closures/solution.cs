using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    // Return answer where answer[k] is the size of the largest cluster of
    // towns right after the first k + 1 road closures.
    public static int[] LargestClusterAfterClosures(int n, int[][] roads, int[] closures)
    {
        // TODO: implement
        return new int[0];
    }

    private static string Show(int[] values) =>
        values.Length > 20 ? $"length={values.Length}" : "[" + string.Join(", ", values) + "]";

    public static void Main(string[] args)
    {
        const int bigN = 100000;
        int[][] pathRoads = Enumerable.Range(0, bigN - 1).Select(i => new[] { i, i + 1 }).ToArray();
        int[] pathClosures = Enumerable.Range(0, bigN - 1).ToArray();
        int[] pathExpected = Enumerable.Range(0, bigN - 1).Select(k => bigN - 1 - k).ToArray();

        var tests = new List<(string Name, int N, int[][] Roads, int[] Closures, int[] Expected)>
        {
            ("example 1: closing a cycle road splits nothing", 5,
                new[] { new[] { 0, 1 }, new[] { 1, 2 }, new[] { 2, 3 }, new[] { 3, 4 }, new[] { 1, 3 } },
                new[] { 2, 0, 3 }, new[] { 5, 4, 3 }),
            ("example 2: duplicate roads", 6,
                new[] { new[] { 0, 1 }, new[] { 2, 3 }, new[] { 3, 4 }, new[] { 1, 2 }, new[] { 0, 1 }, new[] { 4, 5 } },
                new[] { 3, 0, 4, 2 }, new[] { 4, 4, 4, 2 }),
            ("example 3: everything closes", 4,
                new[] { new[] { 0, 1 }, new[] { 2, 3 } }, new[] { 1, 0 }, new[] { 2, 1 }),
            ("edge: single town, no roads", 1, new int[0][], new int[0], new int[0]),
            ("edge: no closures", 3, new[] { new[] { 0, 1 }, new[] { 1, 2 } }, new int[0], new int[0]),
            ("edge: 100000-town chain closed west to east", bigN, pathRoads, pathClosures, pathExpected),
        };

        foreach (var (name, n, roads, closures, expected) in tests)
        {
            int[][] roadsCopy = roads.Select(r => (int[])r.Clone()).ToArray();
            int[] actual = LargestClusterAfterClosures(n, roadsCopy, (int[])closures.Clone());
            bool ok = actual != null && actual.SequenceEqual(expected);
            string status = ok ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={Show(expected)} actual={Show(actual ?? new int[0])}");
        }
    }
}
