import java.util.*;

public class solution {
    public int minPumpRate(int capacity, int initial, int[] demand) {
        // TODO: implement
        return 0;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        final int N = 100000;
        int[] alternatingSmall = new int[N];
        int[] alternatingLarge = new int[N];
        int[] allFull = new int[N];
        for (int i = 0; i < N; i++) {
            alternatingSmall[i] = i % 2 == 0 ? 0 : 10;
            alternatingLarge[i] = i % 2 == 0 ? 1000000000 : 0;
            allFull[i] = 1000000000;
        }

        Object[][] tests = {
            {"example 1", 10, 2, new int[]{5, 3, 8, 2}, 5},
            {"example 2: spill forces a higher rate", 8, 0, new int[]{0, 0, 0, 7, 7}, 6},
            {"example 3: one hour exceeds capacity", 5, 5, new int[]{1, 6}, -1},
            {"extra: initial water is enough, rate 0", 10, 9, new int[]{3, 0, 4, 2}, 0},
            {"extra: single hour, nothing used", 1, 0, new int[]{0}, 0},
            {"extra: 100000 hours alternating 0 and 10, capacity 10", 10, 0, alternatingSmall, 5},
            {"extra: 100000 hours, large values", 1000000000, 1000000000, alternatingLarge, 500000000},
            {"extra: 100000 hours each needing a full tank", 1000000000, 0, allFull, 1000000000},
        };

        for (Object[] t : tests) {
            int expected = (int) t[4];
            int got = sol.minPumpRate((int) t[1], (int) t[2], ((int[]) t[3]).clone());
            String status = got == expected ? "PASS" : "FAIL";
            System.out.printf("[%s] %s: expected=%d actual=%d%n", status, t[0], expected, got);
        }
    }
}
