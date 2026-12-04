using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public static int[] RejectedClues(int n, int[][] clues)
    {
        // TODO: implement
        return new int[0];
    }

    private static int[][] CopyClues(int[][] clues) =>
        clues.Select(c => (int[])c.Clone()).ToArray();

    public static void Main(string[] args)
    {
        var tests = new List<(string Name, int N, int[][] Clues, int[] Expected)>
        {
            ("example 1", 4, new[] { new[] { 0, 1, 1 }, new[] { 1, 2, 1 }, new[] { 0, 2, 0 }, new[] { 2, 3, 1 }, new[] { 0, 3, 0 } }, new[] { 4 }),
            ("example 2: rejected clue is forgotten", 3, new[] { new[] { 0, 1, 1 }, new[] { 1, 2, 1 }, new[] { 2, 0, 1 }, new[] { 0, 2, 0 } }, new[] { 2 }),
            ("example 3: self-referencing and repeated clues", 5,
                new[] { new[] { 3, 3, 1 }, new[] { 0, 4, 0 }, new[] { 4, 0, 1 }, new[] { 1, 2, 1 }, new[] { 2, 1, 1 }, new[] { 3, 3, 0 } }, new[] { 0, 2 }),
            ("edge: no clues at all", 3, new int[0][], new int[0]),
            ("edge: contradiction right after a same-team clue", 3, new[] { new[] { 0, 1, 0 }, new[] { 0, 1, 1 }, new[] { 1, 2, 1 }, new[] { 0, 2, 1 } }, new[] { 1 }),
            ("edge: parity carried across merged groups", 6,
                new[] { new[] { 0, 1, 1 }, new[] { 2, 3, 1 }, new[] { 4, 5, 0 }, new[] { 1, 3, 0 }, new[] { 0, 2, 0 }, new[] { 5, 0, 1 }, new[] { 4, 1, 1 }, new[] { 2, 5, 0 } }, new[] { 6, 7 }),
        };

        foreach (var (name, n, clues, expected) in tests)
        {
            var got = RejectedClues(n, CopyClues(clues));
            string status = got.SequenceEqual(expected) ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected=[{string.Join(", ", expected)}] got=[{string.Join(", ", got)}]");
        }
    }
}
