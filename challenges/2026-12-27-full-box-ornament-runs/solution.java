import java.util.*;

public class solution {
    public long countCleanRuns(int[] designs, int k) {
        // TODO: implement
        return -1;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        int n = 200000;
        int half = n / 2;
        int[] oneDesign = new int[n];
        Arrays.fill(oneDesign, 5);
        int[] manyDesigns = new int[n];
        for (int i = 0; i < n; i++) manyDesigns[i] = i % half + 1;

        Object[][] tests = {
            {"example 1", new int[]{4, 4, 7, 7, 4, 4}, 2, 7L},
            {"example 2", new int[]{1, 2, 1, 2, 2, 1, 1}, 3, 2L},
            {"example 3: one design never fills a box", new int[]{6, 1, 6, 1, 6}, 3, 0L},
            {"edge: k = 1, every run is clean", new int[]{9, 1000000000, 9}, 1, 6L},
            {"edge: 1 ^ 2 ^ 3 == 0 but nothing pairs up", new int[]{1, 2, 3}, 2, 0L},
            {"large: one design, answer above 32 bits", oneDesign, 2, 10000000000L},
            {"large: 100000 designs, each twice", manyDesigns, 2, 1L},
        };

        for (Object[] t : tests) {
            String name = (String) t[0];
            int[] designs = ((int[]) t[1]).clone();
            int k = (Integer) t[2];
            long expected = (Long) t[3];
            long actual = sol.countCleanRuns(designs, k);
            String status = actual == expected ? "PASS" : "FAIL";
            System.out.println("[" + status + "] " + name + ": expected=" + expected + " actual=" + actual);
        }
    }
}
