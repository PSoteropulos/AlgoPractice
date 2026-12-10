using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public int CountPaverLayouts(string[] patio, int maxSquares)
    {
        // TODO: implement
        return 0;
    }

    public static void Main(string[] args)
    {
        var sol = new Solution();
        string[] open6x6 = Enumerable.Repeat("......", 6).ToArray();

        var cases = new List<(string Name, string[] Patio, int MaxSquares, int Expected)>
        {
            ("example 1", new[] { "...", "..." }, 1, 5),
            ("example 2", new[] { "....", "...." }, 1, 10),
            ("example 3: ring around a planter", new[] { "...", ".#.", "..." }, 3, 2),
            ("extra: only planters (empty layout)", new[] { "#" }, 0, 1),
            ("extra: single open cell", new[] { "." }, 5, 0),
            ("extra: 2x4 with two slabs allowed", new[] { "....", "...." }, 2, 11),
            ("extra: planters in opposite corners", new[] { "...#", "....", "#..." }, 2, 9),
            ("extra: 6x6 bricks only", open6x6, 0, 6728),
            ("extra: 6x6 up to 2 slabs", open6x6, 2, 92460),
            ("extra: 6x6 up to 9 slabs", open6x6, 9, 205879),
        };

        foreach (var (name, patio, maxSquares, expected) in cases)
        {
            int actual = sol.CountPaverLayouts((string[])patio.Clone(), maxSquares);
            string status = actual == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} actual={actual}");
        }
    }
}
