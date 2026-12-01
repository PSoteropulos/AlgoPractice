using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public static int[] BeaconBlackout(int n, int[][] edges, int[] sparks, int[] damp)
    {
        // TODO: implement
        return new[] { 0, 0 };
    }

    public static void Main(string[] args)
    {
        var tests = new List<(string Name, int N, int[][] Edges, int[] Sparks, int[] Damp, int[] Expected)>
        {
            ("example 1", 6,
                new[] { new[] { 0, 1 }, new[] { 1, 2 }, new[] { 2, 3 }, new[] { 3, 4 }, new[] { 1, 5 } },
                new[] { 0 }, new int[0], new[] { 4, 0 }),
            ("example 2", 7,
                new[] { new[] { 0, 1 }, new[] { 1, 2 }, new[] { 2, 3 }, new[] { 3, 4 }, new[] { 4, 5 }, new[] { 5, 6 } },
                new[] { 0, 6 }, new[] { 3 }, new[] { 2, 1 }),
            ("example 3", 5,
                new[] { new[] { 0, 1 }, new[] { 2, 3 } },
                new[] { 4 }, new[] { 1 }, new[] { 0, 4 }),
            ("extra: single beacon", 1, new int[0][], new[] { 0 }, new int[0], new[] { 0, 0 }),
            ("extra: damp beacon forces the long way round", 6,
                new[] { new[] { 0, 1 }, new[] { 1, 2 }, new[] { 0, 3 }, new[] { 3, 4 }, new[] { 4, 5 }, new[] { 5, 2 } },
                new[] { 0 }, new[] { 1 }, new[] { 4, 1 }),
        };

        foreach (var (name, n, edges, sparks, damp, expected) in tests)
        {
            var got = BeaconBlackout(n, edges, sparks, damp);
            string status = got.SequenceEqual(expected) ? "PASS" : "FAIL";
            Console.WriteLine($"{status} {name}: expected=[{string.Join(", ", expected)}] got=[{string.Join(", ", got)}]");
        }
    }
}
