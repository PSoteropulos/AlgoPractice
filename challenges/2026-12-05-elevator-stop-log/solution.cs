using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public static IList<string> SummarizeStops(int[] floors)
    {
        // TODO: implement
        return new List<string>();
    }

    public static void Main(string[] args)
    {
        var tests = new List<(string Name, int[] Floors, string[] Expected)>
        {
            ("example 1", new[] { 3, 4, 5, 6, 9, 8, 7 }, new[] { "3->6", "9->7" }),
            ("example 2: turnaround is not shared", new[] { 1, 2, 3, 2, 1, 1, 0 }, new[] { "1->3", "2->1", "1->0" }),
            ("example 3: basements, repeats and jumps", new[] { -2, -1, 5, 5, 4, 2 }, new[] { "-2->-1", "5", "5->4", "2" }),
            ("edge: empty log", new int[0], new string[0]),
            ("edge: single stop", new[] { 7 }, new[] { "7" }),
            ("edge: zigzag pairs", new[] { 4, 5, 4, 5 }, new[] { "4->5", "4->5" }),
            ("edge: extreme floors", new[] { 10000, -10000 }, new[] { "10000", "-10000" }),
        };

        foreach (var (name, floors, expected) in tests)
        {
            var got = SummarizeStops((int[])floors.Clone());
            string status = got.SequenceEqual(expected) ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected=[{string.Join(", ", expected)}] got=[{string.Join(", ", got)}]");
        }
    }
}
