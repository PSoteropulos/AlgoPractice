import java.util.*;

public class solution {
    // Return [r, happy]: the smallest spin that makes the most guests happy,
    // and how many guests it makes happy.
    public int[] lazySusanSpin(int[] want, int[] reach) {
        // TODO: implement
        return new int[0];
    }

    private static void check(String name, int[] want, int[] reach, int[] expected) {
        int[] actual = new solution().lazySusanSpin(want.clone(), reach.clone());
        String status = Arrays.equals(actual, expected) ? "PASS" : "FAIL";
        System.out.println("[" + status + "] " + name + ": expected=" + Arrays.toString(expected)
                + " actual=" + Arrays.toString(actual));
    }

    public static void main(String[] args) {
        int n = 100000;
        int[] shiftedWant = new int[n];
        int[] mixedReach = new int[n];
        int[] fullReach = new int[n];
        for (int i = 0; i < n; i++) {
            shiftedWant[i] = (i + 40000) % n;
            mixedReach[i] = i % 50000;
            fullReach[i] = n;
        }

        check("example 1: spins wrap past zero",
                new int[]{1, 2, 3, 0, 3, 4}, new int[]{0, 1, 0, 1, 0, 2}, new int[]{5, 4});
        check("example 2: tie goes to the smaller spin",
                new int[]{0, 0, 2, 2}, new int[]{0, 0, 0, 0}, new int[]{0, 2});
        check("example 3: some guests reach everything",
                new int[]{3, 3, 3, 4, 3}, new int[]{0, 2, 1, 0, 9}, new int[]{4, 4});
        check("edge: single guest", new int[]{0}, new int[]{0}, new int[]{0, 1});
        check("edge: reach meets itself across the table",
                new int[]{0, 3, 1, 3}, new int[]{2, 0, 0, 0}, new int[]{0, 2});
        check("edge: 100000 guests, mixed reaches", shiftedWant, mixedReach, new int[]{60000, 100000});
        check("edge: 100000 guests, reach covers the table", new int[n], fullReach, new int[]{0, 100000});
    }
}
