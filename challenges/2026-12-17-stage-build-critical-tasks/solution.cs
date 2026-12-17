using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    // Return the indices of all critical tasks in increasing order, or an
    // empty list if the dependencies contain a cycle.
    public static IList<int> CriticalTasks(int[] durations, int[][] deps)
    {
        // TODO: implement
        return new List<int>();
    }

    private static string Show(IList<int> xs) =>
        xs.Count <= 10 ? "[" + string.Join(", ", xs) + "]" : $"<{xs.Count} items>";

    public static void Main(string[] args)
    {
        const int chainN = 100000;
        int[] chainDurations = Enumerable.Repeat(1, chainN).ToArray();
        int[][] chainDeps = Enumerable.Range(0, chainN - 2).Select(i => new[] { i, i + 1 }).ToArray(); // task 99999 stands alone
        int[] chainExpected = Enumerable.Range(0, chainN - 1).ToArray();

        var tests = new List<(string Name, int[] Durations, int[][] Deps, int[] Expected)>
        {
            ("example 1: one task has slack", new[] { 3, 2, 4, 1, 2 },
                new[] { new[] { 0, 1 }, new[] { 0, 2 }, new[] { 1, 3 }, new[] { 2, 3 }, new[] { 3, 4 } }, new[] { 0, 2, 3, 4 }),
            ("example 2: cycle means no build", new[] { 1, 1, 1 },
                new[] { new[] { 0, 1 }, new[] { 1, 2 }, new[] { 2, 0 } }, new int[0]),
            ("example 3: two separate critical tasks", new[] { 5, 2, 5, 1 },
                new[] { new[] { 1, 3 } }, new[] { 0, 2 }),
            ("edge: single task", new[] { 7 }, new int[0][], new[] { 0 }),
            ("edge: tied paths are both critical", new[] { 1, 2, 2, 1 },
                new[] { new[] { 0, 1 }, new[] { 0, 2 }, new[] { 1, 3 }, new[] { 2, 3 } }, new[] { 0, 1, 2, 3 }),
            ("edge: duplicate dependency", new[] { 2, 3 },
                new[] { new[] { 0, 1 }, new[] { 0, 1 } }, new[] { 0, 1 }),
            ("edge: cycle in one part only", new[] { 1, 1, 1, 1 },
                new[] { new[] { 0, 1 }, new[] { 2, 3 }, new[] { 3, 2 } }, new int[0]),
            ("edge: 99999-task chain plus a loner", chainDurations, chainDeps, chainExpected),
        };

        foreach (var (name, durations, deps, expected) in tests)
        {
            IList<int> actual = CriticalTasks(durations, deps);
            string status = actual.SequenceEqual(expected) ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected={Show(expected)} actual={Show(actual)}");
        }
    }
}
