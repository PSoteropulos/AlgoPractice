using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    // Return { anaCount, benCount }: how many segments each neighbor shovels
    // when Ana works from the west end and Ben from the east end.
    public static int[] ShovelSplit(int[] snow, int anaSpeed, int benSpeed)
    {
        // TODO: implement
        return new int[] { 0, 0 };
    }

    private static string Show(int[] values) => "[" + string.Join(", ", values) + "]";

    public static void Main(string[] args)
    {
        int[] big = Enumerable.Repeat(10000, 100000).ToArray();
        int[] tenOnesThenTen = Enumerable.Repeat(1, 10).Append(10).ToArray();

        var tests = new List<(string Name, int[] Snow, int Ana, int Ben, int[] Expected)>
        {
            ("example 1: equal speeds", new[] { 2, 4, 1, 3, 2 }, 1, 1, new[] { 2, 3 }),
            ("example 2: Ben twice as fast", new[] { 3, 3, 3, 3, 3, 3 }, 1, 2, new[] { 2, 4 }),
            ("example 3: last segment tie goes to Ana", new[] { 1, 2, 1 }, 1, 1, new[] { 2, 1 }),
            ("edge: single segment", new[] { 5 }, 3, 7, new[] { 1, 0 }),
            ("edge: tie in the middle, then more work", tenOnesThenTen, 1, 2, new[] { 7, 4 }),
            ("edge: exact tie that floats get wrong", new[] { 1, 1, 1, 1, 3 }, 10, 10, new[] { 4, 1 }),
            ("edge: 100000 segments, needs 64-bit compare", big, 100, 99, new[] { 50251, 49749 }),
        };

        foreach (var (name, snow, ana, ben, expected) in tests)
        {
            int[] actual = ShovelSplit((int[])snow.Clone(), ana, ben);
            bool ok = actual != null && actual.SequenceEqual(expected);
            string status = ok ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={Show(expected)} actual={Show(actual ?? new int[0])}");
        }
    }
}
