using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public long MinLightingCost(int n, int[][] lights)
    {
        // TODO: implement
        return 0;
    }

    public static void Main(string[] args)
    {
        var sol = new Solution();
        const int Big = 100000;
        var singlesPlusWide = Enumerable.Range(0, Big).Select(i => new[] { i, i, 1 }).ToList();
        singlesPlusWide.Add(new[] { 0, Big - 1, 1000000000 });
        var priceySingles = Enumerable.Range(0, Big).Select(i => new[] { i, i, 1000000000 }).ToArray();
        var pairsPlusWide = Enumerable.Range(0, Big).Select(i => new[] { i, Math.Min(i + 1, Big - 1), 1 }).ToList();
        pairsPlusWide.Add(new[] { 0, Big - 1, 60000 });

        var tests = new (string name, int n, int[][] lights, long expected)[]
        {
            ("example 1", 7, new[] { new[] { 0, 3, 5 }, new[] { 4, 6, 5 }, new[] { 0, 1, 2 }, new[] { 2, 5, 4 }, new[] { 6, 6, 1 }, new[] { 1, 4, 3 } }, 7L),
            ("example 2: stall 2 never lit", 5, new[] { new[] { 0, 1, 3 }, new[] { 3, 4, 2 }, new[] { 1, 1, 1 } }, -1L),
            ("example 3: overlap is cheapest", 4, new[] { new[] { 0, 2, 3 }, new[] { 1, 3, 3 }, new[] { 0, 1, 4 }, new[] { 2, 3, 4 }, new[] { 3, 3, 5 } }, 6L),
            ("extra: single stall, pick cheaper duplicate", 1, new[] { new[] { 0, 0, 7 }, new[] { 0, 0, 3 } }, 3L),
            ("extra: stall 0 never lit", 3, new[] { new[] { 1, 2, 1 } }, -1L),
            ("extra: 100000 cheap singles beat one wide light", Big, singlesPlusWide.ToArray(), 100000L),
            ("extra: 100000 singles at 10^9 each (64-bit total)", Big, priceySingles, 100000000000000L),
            ("extra: 100000 overlapping pairs vs one wide light", Big, pairsPlusWide.ToArray(), 50000L),
        };

        foreach (var (name, n, lights, expected) in tests)
        {
            long got = sol.MinLightingCost(n, lights.Select(l => (int[])l.Clone()).ToArray());
            string status = got == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} actual={got}");
        }
    }
}
