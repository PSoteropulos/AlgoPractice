using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public int MinPumpRate(int capacity, int initial, int[] demand)
    {
        // TODO: implement
        return 0;
    }

    public static void Main(string[] args)
    {
        var sol = new Solution();
        const int N = 100000;
        int[] alternatingSmall = Enumerable.Range(0, N).Select(i => i % 2 == 0 ? 0 : 10).ToArray();
        int[] alternatingLarge = Enumerable.Range(0, N).Select(i => i % 2 == 0 ? 1000000000 : 0).ToArray();
        int[] allFull = Enumerable.Repeat(1000000000, N).ToArray();

        var tests = new (string name, int capacity, int initial, int[] demand, int expected)[]
        {
            ("example 1", 10, 2, new[] { 5, 3, 8, 2 }, 5),
            ("example 2: spill forces a higher rate", 8, 0, new[] { 0, 0, 0, 7, 7 }, 6),
            ("example 3: one hour exceeds capacity", 5, 5, new[] { 1, 6 }, -1),
            ("extra: initial water is enough, rate 0", 10, 9, new[] { 3, 0, 4, 2 }, 0),
            ("extra: single hour, nothing used", 1, 0, new[] { 0 }, 0),
            ("extra: 100000 hours alternating 0 and 10, capacity 10", 10, 0, alternatingSmall, 5),
            ("extra: 100000 hours, large values", 1000000000, 1000000000, alternatingLarge, 500000000),
            ("extra: 100000 hours each needing a full tank", 1000000000, 0, allFull, 1000000000),
        };

        foreach (var (name, capacity, initial, demand, expected) in tests)
        {
            int got = sol.MinPumpRate(capacity, initial, (int[])demand.Clone());
            string status = got == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} actual={got}");
        }
    }
}
