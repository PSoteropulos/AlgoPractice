using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    // Return the largest possible minimum light level across all trays after
    // mounting at most k strips, each covering exactly w consecutive trays.
    public static long MaxMinLight(int[] light, int w, int k)
    {
        // TODO: implement
        return -1;
    }

    public static void Main(string[] args)
    {
        const int bigN = 99999;
        int[] uniform = Enumerable.Repeat(1_000_000_000, bigN).ToArray();
        int[] mixed = Enumerable.Range(0, 100000).Select(i => (int)((long)i * 7919 % 1000003)).ToArray();

        var tests = new List<(string Name, int[] Light, int W, int K, long Expected)>
        {
            ("example 1: two separate dim trays", new[] { 2, 1, 4, 1, 3 }, 2, 4, 3L),
            ("example 2: strips cannot hang off the end", new[] { 5, 5, 0 }, 2, 4, 4L),
            ("example 3: one strip covers the whole bench", new[] { 3, 3, 3, 3 }, 4, 2, 5L),
            ("edge: no strips at all", new[] { 7, 1, 9 }, 2, 0, 1L),
            ("edge: single tray, huge k", new[] { 0 }, 1, 1_000_000_000, 1_000_000_000L),
            ("edge: w = 1, level the row", new[] { 1, 2, 3 }, 1, 3, 3L),
            ("edge: 99999 bright trays, w = 3 (answer > 2^31)", uniform, 3, 1_000_000_000, 1_000_030_000L),
            ("edge: 100000 mixed trays, w = 500", mixed, 500, 1_000_000_000, 5_042_973L),
        };

        foreach (var (name, light, w, k, expected) in tests)
        {
            long actual = MaxMinLight((int[])light.Clone(), w, k);
            string status = actual == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} actual={actual}");
        }
    }
}
