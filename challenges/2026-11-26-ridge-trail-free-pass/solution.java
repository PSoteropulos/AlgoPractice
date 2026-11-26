import java.util.Arrays;

public class solution {
    public int bestHike(int[] parent, int[] values) {
        // TODO: implement
        return -1;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        int bigN = 100000;
        int[] chainParent = new int[bigN];
        for (int i = 0; i < bigN; i++) chainParent[i] = i - 1;
        int[] chainValues = new int[bigN];
        Arrays.fill(chainValues, 1);
        chainValues[50000] = -10000;
        Object[][] tests = {
            {"example 1", new int[]{-1, 0, 0, 1, 1, 2, 5}, new int[]{3, -2, 4, -10, 5, -6, 8}, 15},
            {"example 2", new int[]{-1, 0, 1}, new int[]{-5, -1, -7}, 0},
            {"example 3", new int[]{-1, 2, 3, 4, 0}, new int[]{6, 9, -5, 4, -5}, 14},
            {"extra: single positive", new int[]{-1}, new int[]{7}, 7},
            {"extra: single negative", new int[]{-1}, new int[]{-3}, 0},
            {"extra: skip the bad summit", new int[]{-1, 0, 1, 1, 3}, new int[]{-100, 4, 9, -7, 10}, 14},
            {"extra: long chain", chainParent, chainValues, 99999},
        };
        for (Object[] t : tests) {
            String name = (String) t[0];
            int expected = (Integer) t[3];
            int got = sol.bestHike((int[]) t[1], (int[]) t[2]);
            System.out.println((got == expected ? "PASS" : "FAIL") + " " + name + ": expected=" + expected + " got=" + got);
        }
    }
}
