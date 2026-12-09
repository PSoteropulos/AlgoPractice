using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public long TotalSwing(int[] readings)
    {
        // TODO: implement
        return 0;
    }

    public static void Main(string[] args)
    {
        var sol = new Solution();
        const int N = 100000;
        int[] sawtooth = Enumerable.Range(0, N).Select(i => i % 2 == 0 ? 0 : 10000).ToArray();
        int[] ramps = Enumerable.Range(0, N).Select(i => i % 10001).ToArray();

        var cases = new List<(string Name, int[] Readings, long Expected)>
        {
            ("example 1", new[] { 3, 1, 4 }, 8L),
            ("example 2: repeated readings", new[] { 9, 7, 7, 3 }, 18L),
            ("example 3: all equal", new[] { 5, 5, 5 }, 0L),
            ("extra: single reading", new[] { 42 }, 0L),
            ("extra: strictly increasing", new[] { 1, 2, 3, 4, 5 }, 20L),
            ("extra: alternating with ties", new[] { 6, 1, 6, 1, 6 }, 50L),
            ("extra: 100000 readings, 0/10000 sawtooth", sawtooth, 49999500000000L),
            ("extra: 100000 readings, repeating ramps", ramps, 46666666649880L),
        };

        foreach (var (name, readings, expected) in cases)
        {
            long actual = sol.TotalSwing((int[])readings.Clone());
            string status = actual == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} actual={actual}");
        }
    }
}
