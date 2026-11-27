using System;
using System.Collections.Generic;

public class Solution
{
    public int CountUnbrokenCodes(string[] codes)
    {
        // TODO: implement
        return -1;
    }

    public static void Main(string[] args)
    {
        var sol = new Solution();
        var tallLadder = new List<string>();
        for (int k = 1; k <= 30; k++) tallLadder.Add(new string('a', k));
        for (int k = 2; k <= 30; k++) tallLadder.Add(new string('b', k));

        var tests = new List<(string Name, string[] Codes, int Expected)>
        {
            ("example 1", new[] { "a", "ab", "abc", "bcd", "abd", "bc", "x", "xyz" }, 5),
            ("example 2", new[] { "go", "g", "go", "gone", "gon", "g" }, 4),
            ("example 3", new[] { "abc", "bcd" }, 0),
            ("extra: single letter", new[] { "z" }, 1),
            ("extra: gap in the middle", new[] { "m", "mo", "moon", "moonlit", "mood" }, 2),
            ("extra: tall ladder plus orphan branch", tallLadder.ToArray(), 30),
        };

        foreach (var t in tests)
        {
            int got = sol.CountUnbrokenCodes((string[])t.Codes.Clone());
            string status = got == t.Expected ? "PASS" : "FAIL";
            Console.WriteLine($"{status} {t.Name}: expected={t.Expected} got={got}");
        }
    }
}
