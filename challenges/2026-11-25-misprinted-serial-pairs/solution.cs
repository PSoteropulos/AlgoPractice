using System;
using System.Collections.Generic;

public class Solution
{
    public long CountOneOffPairs(string[] codes)
    {
        // TODO: implement
        return -1;
    }

    public static void Main(string[] args)
    {
        var sol = new Solution();
        var tests = new (string name, string[] codes, long expected)[]
        {
            ("example 1", new[] { "abc", "abd", "xbc", "abc" }, 4),
            ("example 2", new[] { "k9", "k9", "k9" }, 0),
            ("example 3", new[] { "aaaa", "aaab", "aaba", "abaa", "baaa", "bbbb" }, 4),
            ("extra: single code has no pairs", new[] { "z7q" }, 0),
            ("extra: length-1 codes (every distinct pair is one-off)", new[] { "a", "b", "a", "c" }, 5),
            ("extra: duplicate copies each pair separately", new[] { "ab", "ac", "ab", "ac", "bc" }, 6),
        };

        foreach (var (name, codes, expected) in tests)
        {
            long got = sol.CountOneOffPairs(codes);
            Console.WriteLine($"{(got == expected ? "PASS" : "FAIL")} {name}: expected={expected} got={got}");
        }
    }
}
