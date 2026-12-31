import java.util.*;

public class solution {
    static class ListNode {
        int val;
        ListNode next;

        ListNode(int val) {
            this.val = val;
        }
    }

    public int loopDuration(ListNode head) {
        // TODO: implement
        return -1;
    }

    private static ListNode[] build(int[] values, int loopTo) {
        ListNode[] nodes = new ListNode[values.length];
        for (int i = 0; i < nodes.length; i++) nodes[i] = new ListNode(values[i]);
        for (int i = 0; i + 1 < nodes.length; i++) nodes[i].next = nodes[i + 1];
        if (loopTo >= 0) nodes[nodes.length - 1].next = nodes[loopTo];
        return nodes;
    }

    private static boolean isUnchanged(ListNode[] nodes, int[] values, int loopTo) {
        for (int i = 0; i < nodes.length; i++) {
            ListNode tailNext = loopTo >= 0 ? nodes[loopTo] : null;
            ListNode want = i + 1 < nodes.length ? nodes[i + 1] : tailNext;
            if (nodes[i].val != values[i] || nodes[i].next != want) return false;
        }
        return true;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        int[] big = new int[100000];
        Arrays.fill(big, 10000);

        String[] names = {
            "example 1: opening clip is outside the loop",
            "example 2: no loop",
            "example 3: equal lengths, different clips",
            "edge: empty reel",
            "edge: single clip, no loop",
            "edge: single clip repeats itself",
            "edge: whole reel loops",
            "edge: only the last clip repeats",
            "edge: 100000 clips, all in the loop",
            "edge: 100000 clips, short loop at the end",
        };
        int[][] valuesIn = {
            {5, 3, 8, 2},
            {4, 6, 1},
            {7, 7, 7, 7, 7},
            {},
            {9},
            {9},
            {1, 2, 3, 4},
            {1, 2, 3, 4},
            big,
            big,
        };
        int[] loopTo = {1, -1, 3, -1, -1, 0, 0, 3, 0, 99997};
        int[] expected = {13, 0, 14, 0, 0, 9, 10, 4, 1000000000, 30000};

        for (int i = 0; i < names.length; i++) {
            ListNode[] nodes = build(valuesIn[i], loopTo[i]);
            int actual = sol.loopDuration(nodes.length > 0 ? nodes[0] : null);
            boolean unchanged = isUnchanged(nodes, valuesIn[i], loopTo[i]);
            String status = actual == expected[i] && unchanged ? "PASS" : "FAIL";
            String note = unchanged ? "" : " (list was modified)";
            System.out.println("[" + status + "] " + names[i] + ": expected=" + expected[i]
                + " actual=" + actual + note);
        }
    }
}
