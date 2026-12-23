using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    // Return the minimum total minutes to pack every gift in order,
    // starting with the counter set up for paper.
    public static int MinPackingTime(int[] paper, int[] bag, int switchTime)
    {
        // TODO: implement
        return 0;
    }

    public static void Main(string[] args)
    {
        int[] bigPaper = Enumerable.Range(0, 100000).Select(i => i % 2 == 0 ? 10000 : 1).ToArray();
        int[] bigBag = Enumerable.Range(0, 100000).Select(i => i % 2 == 0 ? 1 : 10000).ToArray();

        var tests = new List<(string Name, int[] Paper, int[] Bag, int SwitchTime, int Expected)>
        {
            ("example 1: switch there and back", new[] { 4, 9, 8, 3 }, new[] { 6, 2, 3, 7 }, 3, 18),
            ("example 2: switching never pays off", new[] { 5, 5, 5 }, new[] { 3, 4, 4 }, 5, 15),
            ("example 3: switch pays off over time", new[] { 6, 6, 6 }, new[] { 4, 4, 4 }, 5, 17),
            ("edge: single gift, switch first", new[] { 10 }, new[] { 1 }, 6, 7),
            ("edge: free switching", new[] { 3, 8, 2, 9 }, new[] { 5, 1, 7, 4 }, 0, 10),
            ("edge: stay in bags through a slow gift", new[] { 9, 9, 3, 9, 9 }, new[] { 1, 1, 5, 1, 1 }, 4, 13),
            ("edge: 100000 gifts", bigPaper, bigBag, 10000, 500050000),
        };

        foreach (var (name, paper, bag, switchTime, expected) in tests)
        {
            int actual = MinPackingTime((int[])paper.Clone(), (int[])bag.Clone(), switchTime);
            string status = actual == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} actual={actual}");
        }
    }
}
