using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public int FewestMoves(string start, string[] messages)
    {
        // TODO: implement
        return -1;
    }

    public static void Main(string[] args)
    {
        var sol = new Solution();
        string longRun = new string('a', 99999);

        var tests = new (string name, string start, string[] messages, int expected)[]
        {
            ("example 1", "", new[] { "snow", "snack", "sale" }, 15),
            ("example 2: shared tiles stay on the rail", "party", new[] { "parade", "part", "park" }, 7),
            ("example 3: already shown", "cheers", new[] { "cheers" }, 0),
            ("edge: messages passed on the way down", "abcd", new[] { "a", "abc", "ab" }, 3),
            ("edge: longest message is not the best finish", "winter", new[] { "winters", "ball" }, 12),
            ("large: long strings that differ in the last tile", longRun + "a", new[] { longRun + "b" }, 2),
        };

        foreach (var (name, start, messages, expected) in tests)
        {
            int actual = sol.FewestMoves(start, (string[])messages.Clone());
            string status = actual == expected ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={expected} actual={actual}");
        }
    }
}
