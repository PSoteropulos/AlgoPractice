using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    // Return, for every window of k consecutive risers, the minimum total cost
    // to level all of them to one common integer height.
    public static long[] MinLevelingCosts(int[] heights, int k)
    {
        // TODO: implement
        return Array.Empty<long>();
    }

    private static string Show(long[] xs) =>
        xs.Length <= 10 ? "[" + string.Join(", ", xs) + "]" : $"<{xs.Length} items>";

    private static void Check(string name, int[] heights, int k, long[] expected)
    {
        long[] actual = MinLevelingCosts(heights, k);
        string status = actual.SequenceEqual(expected) ? "PASS" : "FAIL";
        Console.WriteLine($"[{status}] {name}: expected={Show(expected)} actual={Show(actual)}");
    }

    public static void Main(string[] args)
    {
        const int big = 1_000_000_000;
        int[] rampHeights = Enumerable.Range(1, 100000).ToArray();
        long[] rampExpected = Enumerable.Repeat(625025000L, 50000).ToArray();

        Check("example 1: odd window", new[] { 4, 1, 7, 3, 10 }, 3, new long[] { 6, 6, 7 });
        Check("example 2: pairs", new[] { 5, 2, 2, 8 }, 2, new long[] { 3, 0, 6 });
        Check("example 3: even window with duplicates", new[] { 6, 2, 9, 2, 5, 11 }, 4, new long[] { 11, 10, 13 });
        Check("edge: k = 1 is always free", new[] { 3, 8, 1 }, 1, new long[] { 0, 0, 0 });
        Check("edge: already level", new[] { 5, 5, 5, 5 }, 3, new long[] { 0, 0 });
        Check("edge: answer needs 64 bits", new[] { big, 1, big, 1, big, 1, 1 }, 7, new long[] { 2999999997L });
        Check("edge: 100000 risers, k = 50001", rampHeights, 50001, rampExpected);
    }
}
