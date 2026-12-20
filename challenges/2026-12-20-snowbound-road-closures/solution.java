import java.util.*;

public class solution {
    // Return answer where answer[k] is the size of the largest cluster of
    // towns right after the first k + 1 road closures.
    public int[] largestClusterAfterClosures(int n, int[][] roads, int[] closures) {
        // TODO: implement
        return new int[0];
    }

    private static String show(int[] values) {
        return values.length > 20 ? "length=" + values.length : Arrays.toString(values);
    }

    private static void check(String name, int n, int[][] roads, int[] closures, int[] expected) {
        int[][] roadsCopy = new int[roads.length][];
        for (int i = 0; i < roads.length; i++) roadsCopy[i] = roads[i].clone();
        int[] actual = new solution().largestClusterAfterClosures(n, roadsCopy, closures.clone());
        String status = Arrays.equals(actual, expected) ? "PASS" : "FAIL";
        System.out.println("[" + status + "] " + name + ": expected=" + show(expected)
            + " actual=" + show(actual == null ? new int[0] : actual));
    }

    public static void main(String[] args) {
        int bigN = 100000;
        int[][] pathRoads = new int[bigN - 1][];
        int[] pathClosures = new int[bigN - 1];
        int[] pathExpected = new int[bigN - 1];
        for (int i = 0; i < bigN - 1; i++) {
            pathRoads[i] = new int[]{i, i + 1};
            pathClosures[i] = i;
            pathExpected[i] = bigN - 1 - i;
        }

        check("example 1: closing a cycle road splits nothing", 5,
            new int[][]{{0, 1}, {1, 2}, {2, 3}, {3, 4}, {1, 3}}, new int[]{2, 0, 3}, new int[]{5, 4, 3});
        check("example 2: duplicate roads", 6,
            new int[][]{{0, 1}, {2, 3}, {3, 4}, {1, 2}, {0, 1}, {4, 5}}, new int[]{3, 0, 4, 2}, new int[]{4, 4, 4, 2});
        check("example 3: everything closes", 4,
            new int[][]{{0, 1}, {2, 3}}, new int[]{1, 0}, new int[]{2, 1});
        check("edge: single town, no roads", 1, new int[0][], new int[0], new int[0]);
        check("edge: no closures", 3, new int[][]{{0, 1}, {1, 2}}, new int[0], new int[0]);
        check("edge: 100000-town chain closed west to east", bigN, pathRoads, pathClosures, pathExpected);
    }
}
