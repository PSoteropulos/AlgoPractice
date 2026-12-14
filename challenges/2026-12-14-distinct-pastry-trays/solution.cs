using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public static long MinPastriesRemoved(int[] counts)
    {
        // TODO: implement
        return 0;
    }

    public static void Main(string[] args)
    {
        var tests = new List<(string Name, int[] Counts, long Expected)>
        {
            ("example 1: three equal trays", new[] { 3, 3, 3 }, 3L),
            ("example 2: two pairs of duplicates", new[] { 5, 2, 5, 7, 2 }, 2L),
            ("example 3: one tray must be emptied", new[] { 4, 4, 1, 1 }, 2L),
            ("edge: single tray", new[] { 1 }, 0L),
            ("edge: all ones collapse to one tray", new[] { 1, 1, 1, 1, 1 }, 4L),
            ("edge: already distinct", new[] { 9, 1, 4, 7 }, 0L),
            ("edge: long cascade", new[] { 6, 5, 5, 5, 5, 5, 5 }, 15L),
            ("edge: 100000 trays of 10^9 (needs 64-bit)", Enumerable.Repeat(1_000_000_000, 100000).ToArray(), 4_999_950_000L),
        };

        foreach (var (name, counts, expected) in tests)
        {
            long got = MinPastriesRemoved((int[])counts.Clone());
            string status = got == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} got={got}");
        }
    }
}
