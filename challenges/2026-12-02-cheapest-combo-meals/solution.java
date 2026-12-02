import java.util.*;

public class solution {
    public int[] cheapestCombos(int[] mains, int[] sides, int k) {
        // TODO: implement
        return new int[0];
    }

    public static void main(String[] args) {
        solution sol = new solution();
        String[] names = {
            "example 1",
            "example 2: duplicate main prices are separate combos",
            "example 3: k exceeds number of combos",
            "edge: one main, one side, k = 1",
            "edge: every price equal, k = all combos",
            "edge: cheap main dominates the first picks",
        };
        int[][] mainsIn = {{3, 8, 12}, {5, 1, 1}, {10}, {7}, {2, 2}, {100, 1}};
        int[][] sidesIn = {{2, 4, 9}, {2, 6}, {4, 1}, {7}, {3, 3, 3}, {5, 3, 1, 4, 2}};
        int[] ks = {4, 3, 5, 1, 6, 6};
        int[][] expected = {
            {5, 7, 10, 12},
            {3, 3, 7},
            {11, 14},
            {14},
            {5, 5, 5, 5, 5, 5},
            {2, 3, 4, 5, 6, 101},
        };

        for (int i = 0; i < names.length; i++) {
            int[] got = sol.cheapestCombos(mainsIn[i].clone(), sidesIn[i].clone(), ks[i]);
            String status = Arrays.equals(got, expected[i]) ? "PASS" : "FAIL";
            System.out.println("[" + status + "] " + names[i] + ": expected=" + Arrays.toString(expected[i])
                + " got=" + Arrays.toString(got));
        }
    }
}
