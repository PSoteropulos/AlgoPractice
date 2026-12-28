using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public int LastCallMinute(int[] callerOf)
    {
        // TODO: implement
        return -1;
    }

    public static void Main(string[] args)
    {
        var sol = new Solution();
        int n = 100000;
        // 0 calls n-1, n-1 calls n-2, ..., 2 calls 1
        var backwardChain = Enumerable.Range(0, n).Select(i => i == 0 ? -1 : (i + 1) % n).ToArray();

        var tests = new (string name, int[] callerOf, int expected)[]
        {
            ("example 1", new[] { -1, 0, 0, 0, 0, 1, 5 }, 4),
            ("example 2: callers with larger numbers", new[] { -1, 4, 0, 2, 2, 0, 4 }, 5),
            ("example 3: single family", new[] { -1 }, 0),
            ("edge: one family calls everyone", new[] { -1, 0, 0, 0, 0, 0 }, 5),
            ("edge: the last family called has its own list", new[] { -1, 0, 0, 0, 3, 3 }, 5),
            ("large: backward chain", backwardChain, 99999),
        };

        foreach (var (name, callerOf, expected) in tests)
        {
            int actual = sol.LastCallMinute((int[])callerOf.Clone());
            string status = actual == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} actual={actual}");
        }
    }
}
