import java.util.*;

public class solution {
    static class ListNode {
        int val;
        ListNode next;

        ListNode(int val) {
            this.val = val;
        }
    }

    public ListNode ascendingLineup(ListNode head) {
        // TODO: implement
        return head;
    }

    private static List<ListNode> build(int[] values) {
        List<ListNode> nodes = new ArrayList<>();
        for (int v : values) nodes.add(new ListNode(v));
        for (int i = 0; i + 1 < nodes.size(); i++) nodes.get(i).next = nodes.get(i + 1);
        return nodes;
    }

    private static List<ListNode> collect(ListNode head, int limit) {
        List<ListNode> out = new ArrayList<>();
        while (head != null && out.size() <= limit) {
            out.add(head);
            head = head.next;
        }
        return out;
    }

    private static String show(int[] values) {
        return values.length <= 12 ? Arrays.toString(values) : "<" + values.length + " values>";
    }

    public static void main(String[] args) {
        solution sol = new solution();
        int[] longRising = new int[100000];
        for (int i = 0; i < longRising.length; i++) longRising[i] = i + 1;

        String[] names = {
            "example 1: dips are removed, ties stay",
            "example 2: strictly decreasing line",
            "example 3: compare with last who stayed",
            "edge: empty line",
            "edge: single person",
            "edge: all equal heights",
            "edge: tall last person after many dips",
            "edge: 100000 already rising",
        };
        int[][] inputs = {
            {150, 160, 155, 170, 165, 170},
            {180, 170, 160},
            {5, 1, 2, 3, 4, 6},
            {},
            {7},
            {4, 4, 4, 4},
            {9, 3, 8, 2, 7, 1, 9, 10, 9},
            longRising,
        };
        int[][] expected = {
            {150, 160, 170, 170},
            {180},
            {5, 6},
            {},
            {7},
            {4, 4, 4, 4},
            {9, 9, 10},
            longRising,
        };

        for (int i = 0; i < names.length; i++) {
            List<ListNode> originals = build(inputs[i]);
            Set<ListNode> originalSet = Collections.newSetFromMap(new IdentityHashMap<>());
            originalSet.addAll(originals);
            ListNode head = originals.isEmpty() ? null : originals.get(0);
            List<ListNode> resultNodes = collect(sol.ascendingLineup(head), inputs[i].length);
            int[] actual = new int[resultNodes.size()];
            boolean reused = true;
            for (int j = 0; j < resultNodes.size(); j++) {
                actual[j] = resultNodes.get(j).val;
                if (!originalSet.contains(resultNodes.get(j))) reused = false;
            }
            boolean ok = reused && Arrays.equals(actual, expected[i]);
            String status = ok ? "PASS" : "FAIL";
            String note = reused ? "" : " (new nodes created)";
            System.out.println("[" + status + "] " + names[i] + ": expected=" + show(expected[i])
                + " actual=" + show(actual) + note);
        }
    }
}
