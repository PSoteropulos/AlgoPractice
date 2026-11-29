using System;
using System.Collections.Generic;

public class Solution
{
    public int MinStampPurchases(int[] stamps, int[] shop, int target)
    {
        // TODO: implement
        return -1;
    }

    public static void Main(string[] args)
    {
        var sol = new Solution();
        var tests = new List<(string Name, int[] Stamps, int[] Shop, int Target, int Expected)>
        {
            ("example 1", new[] { 1, 3 }, new[] { 2, 5 }, 10, 2),
            ("example 2", new int[0], new[] { 1, 4 }, 20, 8),
            ("example 3", new[] { 2, 6 }, new[] { 3 }, 5, -1),
            ("extra: drawer already enough", new[] { 1, 2, 4 }, new[] { 7 }, 7, 0),
            ("extra: drawer stamp too big", new[] { 5 }, new[] { 1 }, 1, 1),
            ("extra: large target", new int[0], new[] { 1, 3 }, 1000000000, 333333335),
        };

        foreach (var t in tests)
        {
            int got = sol.MinStampPurchases((int[])t.Stamps.Clone(), (int[])t.Shop.Clone(), t.Target);
            string status = got == t.Expected ? "PASS" : "FAIL";
            Console.WriteLine($"{status} {t.Name}: expected={t.Expected} got={got}");
        }
    }
}
