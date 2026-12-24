using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    // Return [r, happy]: the smallest spin that makes the most guests happy,
    // and how many guests it makes happy.
    public static int[] LazySusanSpin(int[] want, int[] reach)
    {
        // TODO: implement
        return new int[0];
    }

    public static void Main(string[] args)
    {
        const int n = 100000;
        int[] shiftedWant = Enumerable.Range(0, n).Select(i => (i + 40000) % n).ToArray();
        int[] mixedReach = Enumerable.Range(0, n).Select(i => i % 50000).ToArray();
        int[] fullReach = Enumerable.Repeat(n, n).ToArray();

        var tests = new List<(string Name, int[] Want, int[] Reach, int[] Expected)>
        {
            ("example 1: spins wrap past zero", new[] { 1, 2, 3, 0, 3, 4 }, new[] { 0, 1, 0, 1, 0, 2 }, new[] { 5, 4 }),
            ("example 2: tie goes to the smaller spin", new[] { 0, 0, 2, 2 }, new[] { 0, 0, 0, 0 }, new[] { 0, 2 }),
            ("example 3: some guests reach everything", new[] { 3, 3, 3, 4, 3 }, new[] { 0, 2, 1, 0, 9 }, new[] { 4, 4 }),
            ("edge: single guest", new[] { 0 }, new[] { 0 }, new[] { 0, 1 }),
            ("edge: reach meets itself across the table", new[] { 0, 3, 1, 3 }, new[] { 2, 0, 0, 0 }, new[] { 0, 2 }),
            ("edge: 100000 guests, mixed reaches", shiftedWant, mixedReach, new[] { 60000, 100000 }),
            ("edge: 100000 guests, reach covers the table", new int[n], fullReach, new[] { 0, 100000 }),
        };

        foreach (var (name, want, reach, expected) in tests)
        {
            int[] actual = LazySusanSpin((int[])want.Clone(), (int[])reach.Clone());
            string status = actual.SequenceEqual(expected) ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected=[{string.Join(", ", expected)}] actual=[{string.Join(", ", actual)}]");
        }
    }
}
