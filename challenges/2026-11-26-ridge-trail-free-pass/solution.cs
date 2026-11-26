using System;
using System.Linq;

public class Solution
{
    public int BestHike(int[] parent, int[] values)
    {
        // TODO: implement
        return -1;
    }

    public static void Main(string[] args)
    {
        var sol = new Solution();
        int bigN = 100000;
        var chainParent = Enumerable.Range(-1, bigN).ToArray();
        var chainValues = Enumerable.Repeat(1, bigN).ToArray();
        chainValues[50000] = -10000;
        var tests = new (string name, int[] parent, int[] values, int expected)[]
        {
            ("example 1", new[] { -1, 0, 0, 1, 1, 2, 5 }, new[] { 3, -2, 4, -10, 5, -6, 8 }, 15),
            ("example 2", new[] { -1, 0, 1 }, new[] { -5, -1, -7 }, 0),
            ("example 3", new[] { -1, 2, 3, 4, 0 }, new[] { 6, 9, -5, 4, -5 }, 14),
            ("extra: single positive", new[] { -1 }, new[] { 7 }, 7),
            ("extra: single negative", new[] { -1 }, new[] { -3 }, 0),
            ("extra: skip the bad summit", new[] { -1, 0, 1, 1, 3 }, new[] { -100, 4, 9, -7, 10 }, 14),
            ("extra: long chain", chainParent, chainValues, 99999),
        };

        foreach (var (name, parent, values, expected) in tests)
        {
            int got = sol.BestHike(parent, values);
            Console.WriteLine($"{(got == expected ? "PASS" : "FAIL")} {name}: expected={expected} got={got}");
        }
    }
}
