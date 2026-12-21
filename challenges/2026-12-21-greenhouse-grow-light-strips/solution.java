import java.util.*;

public class solution {
    // Return the largest possible minimum light level across all trays after
    // mounting at most k strips, each covering exactly w consecutive trays.
    public long maxMinLight(int[] light, int w, int k) {
        // TODO: implement
        return -1;
    }

    private static void check(String name, int[] light, int w, int k, long expected) {
        long actual = new solution().maxMinLight(light.clone(), w, k);
        String status = actual == expected ? "PASS" : "FAIL";
        System.out.println("[" + status + "] " + name + ": expected=" + expected + " actual=" + actual);
    }

    public static void main(String[] args) {
        int bigN = 99999;
        int[] uniform = new int[bigN];
        Arrays.fill(uniform, 1_000_000_000);
        int[] mixed = new int[100000];
        for (int i = 0; i < mixed.length; i++) mixed[i] = (int) ((long) i * 7919 % 1000003);

        check("example 1: two separate dim trays", new int[]{2, 1, 4, 1, 3}, 2, 4, 3L);
        check("example 2: strips cannot hang off the end", new int[]{5, 5, 0}, 2, 4, 4L);
        check("example 3: one strip covers the whole bench", new int[]{3, 3, 3, 3}, 4, 2, 5L);
        check("edge: no strips at all", new int[]{7, 1, 9}, 2, 0, 1L);
        check("edge: single tray, huge k", new int[]{0}, 1, 1_000_000_000, 1_000_000_000L);
        check("edge: w = 1, level the row", new int[]{1, 2, 3}, 1, 3, 3L);
        check("edge: 99999 bright trays, w = 3 (answer > 2^31)", uniform, 3, 1_000_000_000, 1_000_030_000L);
        check("edge: 100000 mixed trays, w = 500", mixed, 500, 1_000_000_000, 5_042_973L);
    }
}
