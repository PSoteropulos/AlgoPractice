import java.util.*;

public class solution {
    public int[] rejectedClues(int n, int[][] clues) {
        // TODO: implement
        return new int[0];
    }

    private static int[][] copyClues(int[][] clues) {
        int[][] out = new int[clues.length][];
        for (int i = 0; i < clues.length; i++) {
            out[i] = clues[i].clone();
        }
        return out;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        String[] names = {
            "example 1",
            "example 2: rejected clue is forgotten",
            "example 3: self-referencing and repeated clues",
            "edge: no clues at all",
            "edge: contradiction right after a same-team clue",
            "edge: parity carried across merged groups",
        };
        int[] ns = {4, 3, 5, 3, 3, 6};
        int[][][] cluesIn = {
            {{0, 1, 1}, {1, 2, 1}, {0, 2, 0}, {2, 3, 1}, {0, 3, 0}},
            {{0, 1, 1}, {1, 2, 1}, {2, 0, 1}, {0, 2, 0}},
            {{3, 3, 1}, {0, 4, 0}, {4, 0, 1}, {1, 2, 1}, {2, 1, 1}, {3, 3, 0}},
            {},
            {{0, 1, 0}, {0, 1, 1}, {1, 2, 1}, {0, 2, 1}},
            {{0, 1, 1}, {2, 3, 1}, {4, 5, 0}, {1, 3, 0}, {0, 2, 0}, {5, 0, 1}, {4, 1, 1}, {2, 5, 0}},
        };
        int[][] expected = {
            {4},
            {2},
            {0, 2},
            {},
            {1},
            {6, 7},
        };

        for (int i = 0; i < names.length; i++) {
            int[] got = sol.rejectedClues(ns[i], copyClues(cluesIn[i]));
            String status = Arrays.equals(got, expected[i]) ? "PASS" : "FAIL";
            System.out.println("[" + status + "] " + names[i] + ": expected=" + Arrays.toString(expected[i])
                + " got=" + Arrays.toString(got));
        }
    }
}
