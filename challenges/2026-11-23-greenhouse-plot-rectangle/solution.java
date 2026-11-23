import java.util.Arrays;

public class solution {
    public int largestPlotArea(int[][] fertility, int threshold) {
        // TODO: implement
        return -1;
    }

    public static void main(String[] args) {
        solution sol = new solution();

        int[][] full = new int[200][200];
        for (int[] row : full) {
            Arrays.fill(row, 10000);
        }
        int[][] checker = new int[5][6];
        for (int r = 0; r < 5; r++) {
            for (int c = 0; c < 6; c++) {
                checker[r][c] = (r + c) % 2;
            }
        }

        Object[][] tests = {
            {"example 1", new int[][] {{5, 3, 1, 4}, {4, 6, 7, 3}, {2, 5, 8, 9}}, 3, 6},
            {"example 2", new int[][] {{2, 7}, {9, 1}}, 10, 0},
            {"example 3", new int[][] {{4, 4, 4, 4, 0, 4}, {0, 4, 4, 4, 4, 4}, {4, 4, 4, 4, 4, 0}}, 4, 9},
            {"extra: single cell passes", new int[][] {{7}}, 7, 1},
            {"extra: single cell fails", new int[][] {{6}}, 7, 0},
            {"extra: threshold 0 accepts all", new int[][] {{0, 0, 0}, {0, 0, 0}}, 0, 6},
            {"extra: checkerboard", checker, 1, 1},
            {"extra: staircase", new int[][] {{1, 0, 1, 1, 1}, {1, 1, 1, 1, 0}, {1, 1, 1, 0, 1}, {1, 1, 0, 1, 1}}, 1, 6},
            {"extra: 200x200 all usable", full, 10000, 40000},
        };

        for (Object[] t : tests) {
            int got = sol.largestPlotArea((int[][]) t[1], (int) t[2]);
            int expected = (int) t[3];
            String status = got == expected ? "PASS" : "FAIL";
            System.out.printf("%s %s: expected=%d got=%d%n", status, t[0], expected, got);
        }
    }
}
