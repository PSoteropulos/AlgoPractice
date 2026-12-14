import java.util.*;

public class solution {
    public long minPastriesRemoved(int[] counts) {
        // TODO: implement
        return 0;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        int[] big = new int[100000];
        Arrays.fill(big, 1_000_000_000);

        String[] names = {
            "example 1: three equal trays",
            "example 2: two pairs of duplicates",
            "example 3: one tray must be emptied",
            "edge: single tray",
            "edge: all ones collapse to one tray",
            "edge: already distinct",
            "edge: long cascade",
            "edge: 100000 trays of 10^9 (needs 64-bit)",
        };
        int[][] countsIn = {
            {3, 3, 3},
            {5, 2, 5, 7, 2},
            {4, 4, 1, 1},
            {1},
            {1, 1, 1, 1, 1},
            {9, 1, 4, 7},
            {6, 5, 5, 5, 5, 5, 5},
            big,
        };
        long[] expected = {3L, 2L, 2L, 0L, 4L, 0L, 15L, 4_999_950_000L};

        for (int i = 0; i < names.length; i++) {
            long got = sol.minPastriesRemoved(countsIn[i].clone());
            String status = got == expected[i] ? "PASS" : "FAIL";
            System.out.println("[" + status + "] " + names[i] + ": expected=" + expected[i] + " got=" + got);
        }
    }
}
