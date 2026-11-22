using System;
using System.Linq;

public class Solution
{
    public int MinTrimLength(int[] songs, int cap)
    {
        // TODO: implement
        return -1;
    }

    public static void Main(string[] args)
    {
        var sol = new Solution();

        int[] big = Enumerable.Repeat(1000000000, 100000).ToArray();

        var tests = new (string name, int[] songs, int cap, int expected)[]
        {
            ("example 1", new[] { 4, 2, 4, 3, 4, 2 }, 1, 3),
            ("example 2", new[] { 1, 2, 3, 1, 2 }, 2, 0),
            ("example 3", new[] { 2, 1, 2, 3, 1, 2, 1 }, 1, 5),
            ("extra: single song", new[] { 9 }, 1, 0),
            ("extra: one artist repeated", new[] { 5, 5, 5, 5 }, 1, 3),
            ("extra: short block in the middle", new[] { 1, 2, 1, 3, 1, 2, 3, 3 }, 2, 2),
            ("extra: large IDs", new[] { 1000000000, 7, 1000000000 }, 1, 1),
            ("extra: 10^5 copies of one artist", big, 1, 99999),
        };

        foreach (var (name, songs, cap, expected) in tests)
        {
            int got = sol.MinTrimLength(songs, cap);
            string status = got == expected ? "PASS" : "FAIL";
            Console.WriteLine($"{status} {name}: expected={expected} got={got}");
        }
    }
}
