using System;
using System.Collections.Generic;
using System.Linq;

public class ListNode
{
    public int Val;
    public ListNode Next;
    public ListNode(int val = 0, ListNode next = null)
    {
        Val = val;
        Next = next;
    }
}

public class Solution
{
    public static ListNode BuildList(int[] values)
    {
        var dummy = new ListNode();
        var cur = dummy;
        foreach (var v in values)
        {
            cur.Next = new ListNode(v);
            cur = cur.Next;
        }
        return dummy.Next;
    }

    // limit guards against accidental cycles in the returned list.
    public static List<int> ToList(ListNode head, int limit)
    {
        var result = new List<int>();
        var node = head;
        while (node != null && result.Count < limit)
        {
            result.Add(node.Val);
            node = node.Next;
        }
        return result;
    }

    public static ListNode OdometerGap(ListNode a, ListNode b)
    {
        // TODO: implement
        return null;
    }

    public static void Main(string[] args)
    {
        var tests = new List<(string Name, int[] A, int[] B, int[] Expected)>
        {
            ("example 1", new[] { 7, 2, 4, 3 }, new[] { 5, 6, 4 }, new[] { 6, 6, 7, 9 }),
            ("example 2: b larger, leading zeros dropped", new[] { 9, 9, 9 }, new[] { 1, 0, 0, 0 }, new[] { 1 }),
            ("example 3: equal readings", new[] { 4, 0, 2 }, new[] { 4, 0, 2 }, new[] { 0 }),
            ("edge: zero minus a number", new[] { 0 }, new[] { 1, 2, 3 }, new[] { 1, 2, 3 }),
            ("edge: same length, b larger, top digits cancel", new[] { 5, 3, 1, 0 }, new[] { 5, 3, 2, 0 }, new[] { 1, 0 }),
            ("edge: long borrow chain", new[] { 1 }.Concat(Enumerable.Repeat(0, 20)).ToArray(), new[] { 1 },
                Enumerable.Repeat(9, 20).ToArray()),
        };

        foreach (var (name, a, b, expected) in tests)
        {
            var result = OdometerGap(BuildList(a), BuildList(b));
            var actual = ToList(result, a.Length + b.Length + 2);
            string status = actual.SequenceEqual(expected) ? "PASS" : "FAIL";
            Console.WriteLine($"[{status}] {name}: expected=[{string.Join(", ", expected)}] actual=[{string.Join(", ", actual)}]");
        }
    }
}
