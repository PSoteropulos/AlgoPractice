import java.util.*;

public class solution {
    // Return [harmony, moves]: the largest reachable GCD of all ratios, and
    // the fewest single-gear moves needed to reach it.
    public int[] primeGearShuffle(int[] ratios) {
        // TODO: implement
        return new int[0];
    }

    private static void check(String name, int[] ratios, int[] expected) {
        int[] actual = new solution().primeGearShuffle(ratios.clone());
        String status = Arrays.equals(actual, expected) ? "PASS" : "FAIL";
        System.out.println("[" + status + "] " + name + ": expected=" + Arrays.toString(expected)
                + " actual=" + Arrays.toString(actual));
    }

    public static void main(String[] args) {
        int[] alternating = new int[100000];
        for (int i = 0; i < alternating.length; i++) alternating[i] = i % 2 == 0 ? 1 : 720720;
        int[] bigPrimes = new int[100000];
        Arrays.fill(bigPrimes, 999983);

        check("example 1: swap a 2 and a 3", new int[]{4, 9, 6}, new int[]{6, 2});
        check("example 2: one box supplies two others", new int[]{8, 1, 5, 2}, new int[]{2, 2});
        check("example 3: nothing can be shared", new int[]{7, 3, 10}, new int[]{1, 0});
        check("edge: single gearbox", new int[]{360}, new int[]{360, 0});
        check("edge: all gearboxes empty", new int[]{1, 1}, new int[]{1, 0});
        check("edge: leftover gears, repeated prime", new int[]{1024, 1, 1}, new int[]{8, 6});
        check("edge: 100000 boxes, half of them empty", alternating, new int[]{12, 150000});
        check("edge: 100000 boxes, one large prime each", bigPrimes, new int[]{999983, 0});
    }
}
