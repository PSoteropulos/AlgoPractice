using System;
using System.Collections.Generic;

public class Solution
{
    public static int MinCorrections(string s, string[] words)
    {
        // TODO: implement
        return 0;
    }

    public static void Main(string[] args)
    {
        var tests = new List<(string Name, string S, string[] Words, int Expected)>
        {
            ("example 1: two damaged words", "cqtdig", new[] { "cat", "dog" }, 2),
            ("example 2: exact split beats longest match", "abzde", new[] { "abc", "de", "ab", "zde" }, 0),
            ("example 3: no valid cut", "hello", new[] { "help", "lo" }, -1),
            ("edge: single damaged letter", "a", new[] { "b" }, 1),
            ("edge: two damaged letters in one word", "xxt", new[] { "cat" }, -1),
            ("edge: reuse short words", "aaaa", new[] { "a", "aa" }, 0),
            ("edge: mix of exact and damaged", "meetatdawm", new[] { "meet", "at", "dawn", "dusk" }, 1),
        };

        foreach (var (name, s, words, expected) in tests)
        {
            int got = MinCorrections(s, (string[])words.Clone());
            string status = got == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} got={got}");
        }
    }
}
