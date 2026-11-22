import java.util.Arrays;

public class solution {
    public int minTrimLength(int[] songs, int cap) {
        // TODO: implement
        return -1;
    }

    public static void main(String[] args) {
        solution sol = new solution();

        int[] big = new int[100000];
        Arrays.fill(big, 1000000000);

        Object[][] tests = {
            {"example 1", new int[] {4, 2, 4, 3, 4, 2}, 1, 3},
            {"example 2", new int[] {1, 2, 3, 1, 2}, 2, 0},
            {"example 3", new int[] {2, 1, 2, 3, 1, 2, 1}, 1, 5},
            {"extra: single song", new int[] {9}, 1, 0},
            {"extra: one artist repeated", new int[] {5, 5, 5, 5}, 1, 3},
            {"extra: short block in the middle", new int[] {1, 2, 1, 3, 1, 2, 3, 3}, 2, 2},
            {"extra: large IDs", new int[] {1000000000, 7, 1000000000}, 1, 1},
            {"extra: 10^5 copies of one artist", big, 1, 99999},
        };

        for (Object[] t : tests) {
            int got = sol.minTrimLength((int[]) t[1], (int) t[2]);
            int expected = (int) t[3];
            String status = got == expected ? "PASS" : "FAIL";
            System.out.printf("%s %s: expected=%d got=%d%n", status, t[0], expected, got);
        }
    }
}
