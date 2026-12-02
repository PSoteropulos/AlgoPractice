using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public static int[] CheapestCombos(int[] mains, int[] sides, int k)
    {
        // TODO: implement
        return new int[0];
    }

    public static void Main(string[] args)
    {
        var tests = new List<(string Name, int[] Mains, int[] Sides, int K, int[] Expected)>
        {
            ("example 1", new[] { 3, 8, 12 }, new[] { 2, 4, 9 }, 4, new[] { 5, 7, 10, 12 }),
            ("example 2: duplicate main prices are separate combos", new[] { 5, 1, 1 }, new[] { 2, 6 }, 3, new[] { 3, 3, 7 }),
            ("example 3: k exceeds number of combos", new[] { 10 }, new[] { 4, 1 }, 5, new[] { 11, 14 }),
            ("edge: one main, one side, k = 1", new[] { 7 }, new[] { 7 }, 1, new[] { 14 }),
            ("edge: every price equal, k = all combos", new[] { 2, 2 }, new[] { 3, 3, 3 }, 6, new[] { 5, 5, 5, 5, 5, 5 }),
            ("edge: cheap main dominates the first picks", new[] { 100, 1 }, new[] { 5, 3, 1, 4, 2 }, 6, new[] { 2, 3, 4, 5, 6, 101 }),
        };

        foreach (var (name, mains, sides, k, expected) in tests)
        {
            var got = CheapestCombos((int[])mains.Clone(), (int[])sides.Clone(), k);
            string status = got.SequenceEqual(expected) ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected=[{string.Join(", ", expected)}] got=[{string.Join(", ", got)}]");
        }
    }
}
