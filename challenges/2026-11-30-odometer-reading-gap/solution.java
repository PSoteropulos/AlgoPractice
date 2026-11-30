import java.util.*;

public class solution {

    static class ListNode {
        int val;
        ListNode next;
        ListNode(int val) {
            this.val = val;
        }
    }

    public static ListNode buildList(int[] values) {
        ListNode dummy = new ListNode(0);
        ListNode cur = dummy;
        for (int v : values) {
            cur.next = new ListNode(v);
            cur = cur.next;
        }
        return dummy.next;
    }

    // limit guards against accidental cycles in the returned list.
    public static List<Integer> toList(ListNode head, int limit) {
        List<Integer> result = new ArrayList<>();
        ListNode node = head;
        while (node != null && result.size() < limit) {
            result.add(node.val);
            node = node.next;
        }
        return result;
    }

    public static ListNode odometerGap(ListNode a, ListNode b) {
        // TODO: implement
        return null;
    }

    private static int[] repeat(int value, int count) {
        int[] arr = new int[count];
        Arrays.fill(arr, value);
        return arr;
    }

    public static void main(String[] args) {
        int[] longA = new int[21];
        longA[0] = 1;

        List<Object[]> tests = new ArrayList<>();
        tests.add(new Object[]{"example 1", new int[]{7, 2, 4, 3}, new int[]{5, 6, 4},
                new int[]{6, 6, 7, 9}});
        tests.add(new Object[]{"example 2: b larger, leading zeros dropped", new int[]{9, 9, 9},
                new int[]{1, 0, 0, 0}, new int[]{1}});
        tests.add(new Object[]{"example 3: equal readings", new int[]{4, 0, 2}, new int[]{4, 0, 2},
                new int[]{0}});
        tests.add(new Object[]{"edge: zero minus a number", new int[]{0}, new int[]{1, 2, 3},
                new int[]{1, 2, 3}});
        tests.add(new Object[]{"edge: same length, b larger, top digits cancel",
                new int[]{5, 3, 1, 0}, new int[]{5, 3, 2, 0}, new int[]{1, 0}});
        tests.add(new Object[]{"edge: long borrow chain", longA, new int[]{1}, repeat(9, 20)});

        for (Object[] test : tests) {
            String name = (String) test[0];
            int[] a = (int[]) test[1];
            int[] b = (int[]) test[2];
            List<Integer> expected = new ArrayList<>();
            for (int v : (int[]) test[3]) expected.add(v);

            ListNode result = odometerGap(buildList(a), buildList(b));
            List<Integer> actual = toList(result, a.length + b.length + 2);

            String status = actual.equals(expected) ? "PASS" : "FAIL";
            System.out.println("[" + status + "] " + name + ": expected=" + expected
                    + " actual=" + actual);
        }
    }
}
