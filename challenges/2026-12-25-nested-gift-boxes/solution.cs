using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    // Return how many boxes have contents weighing strictly more than the
    // box itself.
    public static int CountOverstuffed(int[] log)
    {
        // TODO: implement
        return -1;
    }

    public static void Main(string[] args)
    {
        int[] deep = Enumerable.Range(0, 100000).Select(i => i < 50000 ? 1 : 0).ToArray();
        int[] heavy = Enumerable.Repeat(-10000, 100000).ToArray();
        heavy[0] = 10000;
        heavy[heavy.Length - 1] = 0;

        var tests = new List<(string Name, int[] Log, int Expected)>
        {
            ("example 1: inner box weight counts", new[] { 10, -3, 4, -6, 0, 0 }, 2),
            ("example 2: ties and separate boxes", new[] { 5, -5, 0, 9, 3, 0, 2, -4, 0, 0 }, 1),
            ("example 3: gift added after inner boxes", new[] { 7, 1, 1, 1, 0, 0, 0, -5, 0 }, 2),
            ("edge: single empty box", new[] { 4, 0 }, 0),
            ("edge: gifts before and after an inner box", new[] { 6, -2, 3, -1, 0, -1, 0 }, 1),
            ("edge: 50000 nested boxes", deep, 49998),
            ("edge: 99998 heavy gifts in one box", heavy, 1),
        };

        foreach (var (name, log, expected) in tests)
        {
            int actual = CountOverstuffed((int[])log.Clone());
            string status = actual == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} actual={actual}");
        }
    }
}
