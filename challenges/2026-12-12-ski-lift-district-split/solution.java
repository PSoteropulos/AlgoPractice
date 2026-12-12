import java.util.*;

public class solution {
    public int minDistrictGap(int[] loads, int[][] edges) {
        // TODO: implement
        return -1;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        int chainN = 99999;
        int[] chainLoads = new int[chainN];
        Arrays.fill(chainLoads, 1);
        int[][] chainEdges = new int[chainN - 1][];
        for (int i = 0; i + 1 < chainN; i++) chainEdges[i] = new int[]{i, i + 1};

        Object[][] tests = {
            {"example 1", new int[]{5, 3, 8, 2, 6, 4},
                new int[][]{{0, 1}, {0, 2}, {1, 3}, {1, 4}, {2, 5}}, 4},
            {"example 2", new int[]{7, 7}, new int[][]{{1, 0}}, 0},
            {"example 3: unsplittable hub", new int[]{1, 10, 1, 1},
                new int[][]{{1, 0}, {1, 2}, {1, 3}}, 11},
            {"edge: all zero loads", new int[]{0, 0, 0}, new int[][]{{0, 1}, {1, 2}}, 0},
            {"edge: heavy end, edges reversed and shuffled", new int[]{10, 1, 1, 1, 1},
                new int[][]{{4, 3}, {2, 3}, {1, 2}, {0, 1}}, 6},
            {"edge: long odd chain", chainLoads, chainEdges, 1},
        };

        for (Object[] t : tests) {
            String name = (String) t[0];
            int[] loads = ((int[]) t[1]).clone();
            int[][] src = (int[][]) t[2];
            int[][] edges = new int[src.length][];
            for (int i = 0; i < src.length; i++) edges[i] = src[i].clone();
            int expected = (Integer) t[3];
            int actual = sol.minDistrictGap(loads, edges);
            String status = actual == expected ? "PASS" : "FAIL";
            System.out.println("[" + status + "] " + name + ": expected=" + expected + " actual=" + actual);
        }
    }
}
