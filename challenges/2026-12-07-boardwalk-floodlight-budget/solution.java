import java.util.*;

public class solution {
    public long minLightingCost(int n, int[][] lights) {
        // TODO: implement
        return 0;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        final int BIG = 100000;
        int[][] singlesPlusWide = new int[BIG + 1][];
        int[][] priceySingles = new int[BIG][];
        int[][] pairsPlusWide = new int[BIG + 1][];
        for (int i = 0; i < BIG; i++) {
            singlesPlusWide[i] = new int[]{i, i, 1};
            priceySingles[i] = new int[]{i, i, 1000000000};
            pairsPlusWide[i] = new int[]{i, Math.min(i + 1, BIG - 1), 1};
        }
        singlesPlusWide[BIG] = new int[]{0, BIG - 1, 1000000000};
        pairsPlusWide[BIG] = new int[]{0, BIG - 1, 60000};

        Object[][] tests = {
            {"example 1", 7, new int[][]{{0, 3, 5}, {4, 6, 5}, {0, 1, 2}, {2, 5, 4}, {6, 6, 1}, {1, 4, 3}}, 7L},
            {"example 2: stall 2 never lit", 5, new int[][]{{0, 1, 3}, {3, 4, 2}, {1, 1, 1}}, -1L},
            {"example 3: overlap is cheapest", 4, new int[][]{{0, 2, 3}, {1, 3, 3}, {0, 1, 4}, {2, 3, 4}, {3, 3, 5}}, 6L},
            {"extra: single stall, pick cheaper duplicate", 1, new int[][]{{0, 0, 7}, {0, 0, 3}}, 3L},
            {"extra: stall 0 never lit", 3, new int[][]{{1, 2, 1}}, -1L},
            {"extra: 100000 cheap singles beat one wide light", BIG, singlesPlusWide, 100000L},
            {"extra: 100000 singles at 10^9 each (64-bit total)", BIG, priceySingles, 100000000000000L},
            {"extra: 100000 overlapping pairs vs one wide light", BIG, pairsPlusWide, 50000L},
        };

        for (Object[] t : tests) {
            int[][] src = (int[][]) t[2];
            int[][] copied = new int[src.length][];
            for (int i = 0; i < src.length; i++) copied[i] = src[i].clone();
            long expected = (long) t[3];
            long got = sol.minLightingCost((int) t[1], copied);
            String status = got == expected ? "PASS" : "FAIL";
            System.out.printf("[%s] %s: expected=%d actual=%d%n", status, t[0], expected, got);
        }
    }
}
