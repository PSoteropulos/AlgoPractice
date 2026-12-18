import java.util.*;

public class solution {
    // Return, for every window of k consecutive risers, the minimum total cost
    // to level all of them to one common integer height.
    public long[] minLevelingCosts(int[] heights, int k) {
        // TODO: implement
        return new long[0];
    }

    private static String show(long[] xs) {
        return xs.length <= 10 ? Arrays.toString(xs) : "<" + xs.length + " items>";
    }

    private static void check(String name, int[] heights, int k, long[] expected) {
        long[] actual = new solution().minLevelingCosts(heights, k);
        String status = Arrays.equals(actual, expected) ? "PASS" : "FAIL";
        System.out.println("[" + status + "] " + name + ": expected=" + show(expected) + " actual=" + show(actual));
    }

    public static void main(String[] args) {
        final int big = 1_000_000_000;
        int[] rampHeights = new int[100000];
        for (int i = 0; i < rampHeights.length; i++) rampHeights[i] = i + 1;
        long[] rampExpected = new long[50000];
        Arrays.fill(rampExpected, 625025000L);

        check("example 1: odd window", new int[]{4, 1, 7, 3, 10}, 3, new long[]{6, 6, 7});
        check("example 2: pairs", new int[]{5, 2, 2, 8}, 2, new long[]{3, 0, 6});
        check("example 3: even window with duplicates", new int[]{6, 2, 9, 2, 5, 11}, 4, new long[]{11, 10, 13});
        check("edge: k = 1 is always free", new int[]{3, 8, 1}, 1, new long[]{0, 0, 0});
        check("edge: already level", new int[]{5, 5, 5, 5}, 3, new long[]{0, 0});
        check("edge: answer needs 64 bits", new int[]{big, 1, big, 1, big, 1, 1}, 7, new long[]{2999999997L});
        check("edge: 100000 risers, k = 50001", rampHeights, 50001, rampExpected);
    }
}
