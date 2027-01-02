using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public int FewestPushes(string[] pond)
    {
        // TODO: implement
        return 0;
    }

    public static void Main(string[] args)
    {
        var sol = new Solution();

        // Every push moves one square, so the sled has to cross the grid step by step.
        var drifts = Enumerable.Repeat(new string('*', 200), 200).ToArray();
        drifts[0] = "S" + new string('*', 199);
        drifts[199] = new string('*', 199) + "C";

        // One long winding corridor: even rows are open, odd rows have a single gap.
        var corridor = new string[199];
        for (int r = 0; r < 199; r++)
        {
            if (r % 2 == 0) corridor[r] = new string('.', 200);
            else if (r % 4 == 1) corridor[r] = new string('#', 199) + ".";
            else corridor[r] = "." + new string('#', 199);
        }
        corridor[0] = "S" + new string('.', 199);
        corridor[198] = "C" + new string('.', 199);

        var tests = new (string name, string[] pond, int expected)[]
        {
            ("example 1", new[] { "S..OC", "..*..", "#...." }, 4),
            ("example 2: sliding across C does not count", new[] { "S.C..", ".....", "..*.." }, 3),
            ("example 3: only corners are reachable", new[] { "S...", "..C.", "...." }, -1),
            ("edge: C is adjacent but water lies beyond", new[] { "SCO" }, -1),
            ("edge: single column", new[] { "S", "*", ".", "C" }, 2),
            ("large: 200 x 200 snowdrifts", drifts, 398),
            ("large: 199 x 200 winding corridor", corridor, 199),
        };

        foreach (var (name, pond, expected) in tests)
        {
            int actual = sol.FewestPushes((string[])pond.Clone());
            string status = actual == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} actual={actual}");
        }
    }
}
