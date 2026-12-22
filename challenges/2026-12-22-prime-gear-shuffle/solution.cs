using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    // Return [harmony, moves]: the largest reachable GCD of all ratios, and
    // the fewest single-gear moves needed to reach it.
    public static int[] PrimeGearShuffle(int[] ratios)
    {
        // TODO: implement
        return new int[0];
    }

    public static void Main(string[] args)
    {
        int[] alternating = Enumerable.Range(0, 100000).Select(i => i % 2 == 0 ? 1 : 720720).ToArray();
        int[] bigPrimes = Enumerable.Repeat(999983, 100000).ToArray();

        var tests = new List<(string Name, int[] Ratios, int[] Expected)>
        {
            ("example 1: swap a 2 and a 3", new[] { 4, 9, 6 }, new[] { 6, 2 }),
            ("example 2: one box supplies two others", new[] { 8, 1, 5, 2 }, new[] { 2, 2 }),
            ("example 3: nothing can be shared", new[] { 7, 3, 10 }, new[] { 1, 0 }),
            ("edge: single gearbox", new[] { 360 }, new[] { 360, 0 }),
            ("edge: all gearboxes empty", new[] { 1, 1 }, new[] { 1, 0 }),
            ("edge: leftover gears, repeated prime", new[] { 1024, 1, 1 }, new[] { 8, 6 }),
            ("edge: 100000 boxes, half of them empty", alternating, new[] { 12, 150000 }),
            ("edge: 100000 boxes, one large prime each", bigPrimes, new[] { 999983, 0 }),
        };

        foreach (var (name, ratios, expected) in tests)
        {
            int[] actual = PrimeGearShuffle((int[])ratios.Clone());
            string status = actual.SequenceEqual(expected) ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected=[{string.Join(", ", expected)}] actual=[{string.Join(", ", actual)}]");
        }
    }
}
