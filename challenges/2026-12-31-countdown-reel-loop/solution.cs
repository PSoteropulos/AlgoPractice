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
    public static int LoopDuration(ListNode head)
    {
        // TODO: implement
        return -1;
    }

    private static List<ListNode> Build(int[] values, int loopTo)
    {
        var nodes = values.Select(v => new ListNode(v)).ToList();
        for (int i = 0; i + 1 < nodes.Count; i++) nodes[i].next = nodes[i + 1];
        if (loopTo >= 0) nodes[nodes.Count - 1].next = nodes[loopTo];
        return nodes;
    }

    private static bool IsUnchanged(List<ListNode> nodes, int[] values, int loopTo)
    {
        for (int i = 0; i < nodes.Count; i++)
        {
            ListNode tailNext = loopTo >= 0 ? nodes[loopTo] : null;
            ListNode want = i + 1 < nodes.Count ? nodes[i + 1] : tailNext;
            if (nodes[i].val != values[i] || !ReferenceEquals(nodes[i].next, want)) return false;
        }
        return true;
    }

    public static void Main(string[] args)
    {
        int[] big = Enumerable.Repeat(10000, 100000).ToArray();

        var tests = new List<(string Name, int[] Values, int LoopTo, int Expected)>
        {
            ("example 1: opening clip is outside the loop", new[] { 5, 3, 8, 2 }, 1, 13),
            ("example 2: no loop", new[] { 4, 6, 1 }, -1, 0),
            ("example 3: equal lengths, different clips", new[] { 7, 7, 7, 7, 7 }, 3, 14),
            ("edge: empty reel", new int[0], -1, 0),
            ("edge: single clip, no loop", new[] { 9 }, -1, 0),
            ("edge: single clip repeats itself", new[] { 9 }, 0, 9),
            ("edge: whole reel loops", new[] { 1, 2, 3, 4 }, 0, 10),
            ("edge: only the last clip repeats", new[] { 1, 2, 3, 4 }, 3, 4),
            ("edge: 100000 clips, all in the loop", big, 0, 1000000000),
            ("edge: 100000 clips, short loop at the end", big, 99997, 30000),
        };

        foreach (var (name, values, loopTo, expected) in tests)
        {
            var nodes = Build(values, loopTo);
            int actual = LoopDuration(nodes.Count > 0 ? nodes[0] : null);
            bool unchanged = IsUnchanged(nodes, values, loopTo);
            string status = actual == expected && unchanged ? "PASS" : "FAIL";
            string note = unchanged ? "" : " (list was modified)";
            Console.WriteLine($"[{status}] {name}: expected={expected} actual={actual}{note}");
        }
    }
}
