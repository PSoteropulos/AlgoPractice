using System;
using System.Collections.Generic;

public class Solution
{
    public int MaxSharedMask(int[] skills, int k)
    {
        // TODO: implement
        return -1;
    }

    public static void Main(string[] args)
    {
        var sol = new Solution();
        var tests = new List<(string Name, int[] Skills, int K, int Expected)>
        {
            ("example 1", new[] { 12, 13, 7, 15, 4 }, 2, 13),
            ("example 2", new[] { 6, 5, 3, 7 }, 3, 4),
            ("example 3", new[] { 8, 7, 7, 1 }, 2, 7),
            ("extra: all zeros", new[] { 0, 0, 0 }, 2, 0),
            ("extra: k equals n", new[] { 7, 14, 28 }, 3, 4),
            ("extra: large values", new[] { 1000000000, 999999999, 1000000000 }, 2, 1000000000),
            ("extra: single robot", new[] { 5 }, 1, 5),
        };

        foreach (var t in tests)
        {
            int got = sol.MaxSharedMask((int[])t.Skills.Clone(), t.K);
            string status = got == t.Expected ? "PASS" : "FAIL";
            Console.WriteLine($"{status} {t.Name}: expected={t.Expected} got={got}");
        }
    }
}
