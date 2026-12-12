using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public int MinDistrictGap(int[] loads, int[][] edges)
    {
        // TODO: implement
        return -1;
    }

    public static void Main(string[] args)
    {
        var sol = new Solution();
        int chainN = 99999;
        var chainLoads = Enumerable.Repeat(1, chainN).ToArray();
        var chainEdges = Enumerable.Range(0, chainN - 1).Select(i => new[] { i, i + 1 }).ToArray();

        var tests = new (string name, int[] loads, int[][] edges, int expected)[]
        {
            ("example 1", new[] { 5, 3, 8, 2, 6, 4 },
                new[] { new[] { 0, 1 }, new[] { 0, 2 }, new[] { 1, 3 }, new[] { 1, 4 }, new[] { 2, 5 } }, 4),
            ("example 2", new[] { 7, 7 }, new[] { new[] { 1, 0 } }, 0),
            ("example 3: unsplittable hub", new[] { 1, 10, 1, 1 },
                new[] { new[] { 1, 0 }, new[] { 1, 2 }, new[] { 1, 3 } }, 11),
            ("edge: all zero loads", new[] { 0, 0, 0 }, new[] { new[] { 0, 1 }, new[] { 1, 2 } }, 0),
            ("edge: heavy end, edges reversed and shuffled", new[] { 10, 1, 1, 1, 1 },
                new[] { new[] { 4, 3 }, new[] { 2, 3 }, new[] { 1, 2 }, new[] { 0, 1 } }, 6),
            ("edge: long odd chain", chainLoads, chainEdges, 1),
        };

        foreach (var (name, loads, edges, expected) in tests)
        {
            int actual = sol.MinDistrictGap((int[])loads.Clone(), edges.Select(e => (int[])e.Clone()).ToArray());
            string status = actual == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} actual={actual}");
        }
    }
}
