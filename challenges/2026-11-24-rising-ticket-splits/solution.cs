using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public IList<IList<string>> RisingSplits(string s)
    {
        // TODO: implement
        return new List<IList<string>> { new List<string> { "?" } };
    }

    private static string Fmt(IEnumerable<IEnumerable<string>> ways) =>
        "[" + string.Join(",", ways.Select(w => "[" + string.Join(",", w.Select(p => "\"" + p + "\"")) + "]")) + "]";

    public static void Main(string[] args)
    {
        var sol = new Solution();
        var tests = new (string name, string s, string[][] expected)[]
        {
            ("example 1", "1234", new[] { new[] {"1", "2", "3", "4"}, new[] {"1", "2", "34"}, new[] {"1", "234"}, new[] {"12", "34"} }),
            ("example 2", "10203", new[] { new[] {"10", "203"} }),
            ("example 3", "11111", new[] { new[] {"1", "1111"}, new[] {"11", "111"} }),
            ("extra: single digit cannot be split", "9", new string[0][]),
            ("extra: lone zero is a valid first piece", "01", new[] { new[] {"0", "1"} }),
            ("extra: leading zeros block every split", "0012", new string[0][]),
            ("extra: repeated block", "100100100", new[] { new[] {"100", "100100"} }),
        };

        foreach (var (name, s, expected) in tests)
        {
            var got = sol.RisingSplits(s);
            bool ok = got.Count == expected.Length
                && got.Zip(expected, (g, e) => g.SequenceEqual(e)).All(x => x);
            Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {name}: expected={Fmt(expected)} got={Fmt(got)}");
        }
    }
}
