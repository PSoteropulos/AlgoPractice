import java.util.*;

public class solution {
    public long minSparklers(int[] cheer) {
        // TODO: implement
        return 0;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        int n = 100000;
        int[] big = new int[n];
        for (int i = 0; i < n; i++) {
            big[i] = (i + 40000) % n;
        }

        String[] names = {
            "example 1: wrap-around neighbor matters",
            "example 2: everyone ties",
            "example 3: ties next to climbs",
            "edge: smallest table",
            "edge: climb crosses the wrap",
            "edge: descent crosses the wrap",
            "edge: 100000-guest climb (needs 64-bit)",
        };
        int[][] cheerIn = {
            {2, 4, 3, 1},
            {5, 5, 5, 5},
            {1, 3, 3, 2, 2, 4},
            {0, 7, 7},
            {3, 4, 5, 1, 2},
            {2, 1, 5, 4, 3},
            big,
        };
        long[] expected = {8L, 4L, 9L, 5L, 15L, 15L, 5_000_050_000L};

        for (int i = 0; i < names.length; i++) {
            long got = sol.minSparklers(cheerIn[i].clone());
            String status = got == expected[i] ? "PASS" : "FAIL";
            System.out.println("[" + status + "] " + names[i] + ": expected=" + expected[i] + " got=" + got);
        }
    }
}
