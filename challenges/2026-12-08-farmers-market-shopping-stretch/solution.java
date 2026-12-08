import java.util.*;

public class solution {
    public int minWalkDistance(int[] positions, int[] types, int[] need) {
        // TODO: implement
        return 0;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        final int N = 100000;
        int[] evenlySpaced = new int[N];
        int[] alternatingKinds = new int[N];
        int[] wideSpaced = new int[N];
        int[] cyclingKinds = new int[N];
        for (int i = 0; i < N; i++) {
            evenlySpaced[i] = i * 10;
            alternatingKinds[i] = i % 2;
            wideSpaced[i] = i * 10000;
            cyclingKinds[i] = i % 3;
        }

        Object[][] tests = {
            {"example 1", new int[]{1, 3, 4, 8, 10, 11}, new int[]{0, 1, 0, 2, 1, 2}, new int[]{1, 1, 1}, 5},
            {"example 2: duplicate positions, counts of 2", new int[]{0, 2, 2, 5, 6, 9, 12}, new int[]{1, 0, 1, 1, 0, 0, 1}, new int[]{2, 2}, 4},
            {"example 3: not enough kind-1 stalls", new int[]{5, 7, 9}, new int[]{0, 0, 1}, new int[]{1, 2}, -1},
            {"extra: empty shopping list", new int[]{3, 8}, new int[]{0, 1}, new int[]{0, 0}, 0},
            {"extra: everything at one mile marker", new int[]{4, 4, 4}, new int[]{2, 0, 1}, new int[]{1, 1, 1}, 0},
            {"extra: kind with need 0 is ignored", new int[]{0, 10, 20, 21}, new int[]{2, 0, 1, 0}, new int[]{1, 1, 0}, 1},
            {"extra: 100000 stalls, need every stall", evenlySpaced, alternatingKinds, new int[]{N / 2, N / 2}, 999990},
            {"extra: 100000 stalls, three kinds cycling", wideSpaced, cyclingKinds, new int[]{1, 1, 1}, 20000},
        };

        for (Object[] t : tests) {
            int expected = (int) t[4];
            int got = sol.minWalkDistance(((int[]) t[1]).clone(), ((int[]) t[2]).clone(), ((int[]) t[3]).clone());
            String status = got == expected ? "PASS" : "FAIL";
            System.out.printf("[%s] %s: expected=%d actual=%d%n", status, t[0], expected, got);
        }
    }
}
