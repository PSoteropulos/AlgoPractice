import java.util.*;

public class solution {
    public int[] beaconBlackout(int n, int[][] edges, int[] sparks, int[] damp) {
        // TODO: implement
        return new int[] {0, 0};
    }

    public static void main(String[] args) {
        solution sol = new solution();
        String[] names = {
            "example 1",
            "example 2",
            "example 3",
            "extra: single beacon",
            "extra: damp beacon forces the long way round",
        };
        int[] ns = {6, 7, 5, 1, 6};
        int[][][] edgesIn = {
            {{0, 1}, {1, 2}, {2, 3}, {3, 4}, {1, 5}},
            {{0, 1}, {1, 2}, {2, 3}, {3, 4}, {4, 5}, {5, 6}},
            {{0, 1}, {2, 3}},
            {},
            {{0, 1}, {1, 2}, {0, 3}, {3, 4}, {4, 5}, {5, 2}},
        };
        int[][] sparksIn = {{0}, {0, 6}, {4}, {0}, {0}};
        int[][] dampIn = {{}, {3}, {1}, {}, {1}};
        int[][] expected = {{4, 0}, {2, 1}, {0, 4}, {0, 0}, {4, 1}};

        for (int i = 0; i < names.length; i++) {
            int[] got = sol.beaconBlackout(ns[i], edgesIn[i], sparksIn[i].clone(), dampIn[i].clone());
            String status = Arrays.equals(got, expected[i]) ? "PASS" : "FAIL";
            System.out.println(status + " " + names[i] + ": expected=" + Arrays.toString(expected[i])
                + " got=" + Arrays.toString(got));
        }
    }
}
