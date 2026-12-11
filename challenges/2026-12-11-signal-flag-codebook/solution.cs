using System;
using System.Collections.Generic;

public class Solution
{
    public static int FirstBreak(string flags, string[] words)
    {
        // TODO: implement
        return 0;
    }

    public static void Main(string[] args)
    {
        var tests = new List<(string Name, string Flags, string[] Words, int Expected)>
        {
            ("example 1: fully consistent", "ABAC", new[] { "sail", "port", "sail", "dock" }, -1),
            ("example 2: flag reused for a new word", "ABBA", new[] { "north", "south", "south", "west" }, 3),
            ("example 3: word reused by a new flag", "ABC", new[] { "red", "blue", "red" }, 2),
            ("edge: single pair", "Z", new[] { "zulu" }, -1),
            ("edge: more words than flags", "AA", new[] { "x", "x", "y" }, 2),
            ("edge: more flags than words", "ABAB", new[] { "a", "b", "a" }, 3),
            ("edge: break wins over length mismatch", "AAB", new[] { "x", "y" }, 1),
            ("edge: two flags, one word", "AB", new[] { "go", "go" }, 1),
        };

        foreach (var (name, flags, words, expected) in tests)
        {
            int got = FirstBreak(flags, (string[])words.Clone());
            string status = got == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} got={got}");
        }
    }
}
