using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public static long MinSparklers(int[] cheer)
    {
        // TODO: implement
        return 0;
    }

    public static void Main(string[] args)
    {
        const int n = 100000;
        var tests = new List<(string Name, int[] Cheer, long Expected)>
        {
            ("example 1: wrap-around neighbor matters", new[] { 2, 4, 3, 1 }, 8L),
            ("example 2: everyone ties", new[] { 5, 5, 5, 5 }, 4L),
            ("example 3: ties next to climbs", new[] { 1, 3, 3, 2, 2, 4 }, 9L),
            ("edge: smallest table", new[] { 0, 7, 7 }, 5L),
            ("edge: climb crosses the wrap", new[] { 3, 4, 5, 1, 2 }, 15L),
            ("edge: descent crosses the wrap", new[] { 2, 1, 5, 4, 3 }, 15L),
            ("edge: 100000-guest climb (needs 64-bit)", Enumerable.Range(0, n).Select(i => (i + 40000) % n).ToArray(), 5_000_050_000L),
        };

        foreach (var (name, cheer, expected) in tests)
        {
            long got = MinSparklers((int[])cheer.Clone());
            string status = got == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} got={got}");
        }
    }
}
