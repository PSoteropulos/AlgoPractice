import java.util.*;

public class solution {
    public long bestTrio(int m, int[] tubes, int[] cheers) {
        // TODO: implement
        return 0;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        int n = 200000;
        // Every show but the last two uses tube 0, so any trio must include both of them.
        int[] bigTubes = new int[n];
        int[] bigCheers = new int[n];
        for (int i = 0; i < n - 2; i++) {
            bigTubes[i] = (2 * i + 1) % 16384;
            bigCheers[i] = i + 1;
        }
        bigTubes[n - 2] = 4096;
        bigTubes[n - 1] = 8192;
        bigCheers[n - 2] = 1000000000;
        bigCheers[n - 1] = 1000000000;

        Object[][] tests = {
            {"example 1", 5, new int[]{7, 24, 1, 6, 8}, new int[]{10, 9, 4, 5, 6}, 18L},
            {"example 2: only duets fit", 4, new int[]{3, 5, 6, 8}, new int[]{10, 20, 30, 40}, -1L},
            {"example 3: identical masks clash", 6, new int[]{1, 2, 2, 4, 56}, new int[]{5, 8, 8, 1, 3}, 16L},
            {"edge: fewer than three shows", 2, new int[]{1, 2}, new int[]{5, 6}, -1L},
            {"edge: m = 14, answer above 32 bits", 14, new int[]{16383, 1, 8192, 8190}, new int[]{1000000000, 1000000000, 1000000000, 1000000000}, 3000000000L},
            {"large: 200000 shows, m = 14", 14, bigTubes, bigCheers, 2000198656L},
        };

        for (Object[] t : tests) {
            String name = (String) t[0];
            int m = (Integer) t[1];
            int[] tubes = ((int[]) t[2]).clone();
            int[] cheers = ((int[]) t[3]).clone();
            long expected = (Long) t[4];
            long actual = sol.bestTrio(m, tubes, cheers);
            String status = actual == expected ? "PASS" : "FAIL";
            System.out.println("[" + status + "] " + name + ": expected=" + expected + " actual=" + actual);
        }
    }
}
