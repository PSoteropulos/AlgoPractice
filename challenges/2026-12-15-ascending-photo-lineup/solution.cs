using System;
using System.Collections.Generic;
using System.Linq;

public class ListNode
{
    public int val;
    public ListNode next;

    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }
}

public class Solution
{
    public static ListNode AscendingLineup(ListNode head)
    {
        // TODO: implement
        return head;
    }

    private static (ListNode Head, List<ListNode> Nodes) Build(int[] values)
    {
        var nodes = values.Select(v => new ListNode(v)).ToList();
        for (int i = 0; i + 1 < nodes.Count; i++) nodes[i].next = nodes[i + 1];
        return (nodes.Count > 0 ? nodes[0] : null, nodes);
    }

    private static List<ListNode> Collect(ListNode head, int limit)
    {
        var output = new List<ListNode>();
        while (head != null && output.Count <= limit)
        {
            output.Add(head);
            head = head.next;
        }
        return output;
    }

    private static string Show(int[] values) =>
        values.Length <= 12 ? "[" + string.Join(", ", values) + "]" : $"<{values.Length} values>";

    public static void Main(string[] args)
    {
        int[] longRising = Enumerable.Range(1, 100000).ToArray();

        var tests = new List<(string Name, int[] Values, int[] Expected)>
        {
            ("example 1: dips are removed, ties stay", new[] { 150, 160, 155, 170, 165, 170 }, new[] { 150, 160, 170, 170 }),
            ("example 2: strictly decreasing line", new[] { 180, 170, 160 }, new[] { 180 }),
            ("example 3: compare with last who stayed", new[] { 5, 1, 2, 3, 4, 6 }, new[] { 5, 6 }),
            ("edge: empty line", new int[0], new int[0]),
            ("edge: single person", new[] { 7 }, new[] { 7 }),
            ("edge: all equal heights", new[] { 4, 4, 4, 4 }, new[] { 4, 4, 4, 4 }),
            ("edge: tall last person after many dips", new[] { 9, 3, 8, 2, 7, 1, 9, 10, 9 }, new[] { 9, 9, 10 }),
            ("edge: 100000 already rising", longRising, longRising),
        };

        foreach (var (name, values, expected) in tests)
        {
            var (head, originals) = Build(values);
            var originalSet = new HashSet<ListNode>(originals, ReferenceEqualityComparer.Instance);
            var resultNodes = Collect(AscendingLineup(head), values.Length);
            int[] actual = resultNodes.Select(n => n.val).ToArray();
            bool reused = resultNodes.All(n => originalSet.Contains(n));
            bool ok = reused && actual.SequenceEqual(expected);
            string status = ok ? "PASS" : "FAIL";
            string note = reused ? "" : " (new nodes created)";
            Console.WriteLine($"[{status}] {name}: expected={Show(expected)} actual={Show(actual)}{note}");
        }
    }
}
