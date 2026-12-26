using System;
using System.Collections.Generic;

public class Solution
{
    // Return how many different strings of all the pieces form a valid loop.
    public static int CountTrainLoops(int straight, int left, int right)
    {
        // TODO: implement
        return -1;
    }

    public static void Main(string[] args)
    {
        var tests = new List<(string Name, int Straight, int Left, int Right, int Expected)>
        {
            ("example 1: ring with repeated strings", 2, 4, 0, 3),
            ("example 2: one inward corner", 2, 5, 1, 8),
            ("example 3: closes only by reusing a cell", 0, 4, 4, 0),
            ("edge: single straight piece", 1, 0, 0, 0),
            ("edge: smallest loop, clockwise", 0, 0, 4, 1),
            ("edge: odd number of pieces", 3, 4, 0, 0),
            ("edge: curves only", 0, 8, 4, 3),
            ("edge: 18 pieces", 6, 8, 4, 25506),
        };

        foreach (var (name, straight, left, right, expected) in tests)
        {
            int actual = CountTrainLoops(straight, left, right);
            string status = actual == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} actual={actual}");
        }
    }
}
