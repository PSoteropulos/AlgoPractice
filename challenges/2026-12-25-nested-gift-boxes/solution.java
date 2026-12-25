import java.util.Arrays;

public class solution {
    // Return how many boxes have contents weighing strictly more than the
    // box itself.
    public int countOverstuffed(int[] log) {
        // TODO: implement
        return -1;
    }

    private static void check(String name, int[] log, int expected) {
        int actual = new solution().countOverstuffed(log.clone());
        String status = actual == expected ? "PASS" : "FAIL";
        System.out.println("[" + status + "] " + name + ": expected=" + expected + " actual=" + actual);
    }

    public static void main(String[] args) {
        int[] deep = new int[100000];
        Arrays.fill(deep, 0, 50000, 1);
        int[] heavy = new int[100000];
        Arrays.fill(heavy, -10000);
        heavy[0] = 10000;
        heavy[heavy.length - 1] = 0;

        check("example 1: inner box weight counts", new int[]{10, -3, 4, -6, 0, 0}, 2);
        check("example 2: ties and separate boxes", new int[]{5, -5, 0, 9, 3, 0, 2, -4, 0, 0}, 1);
        check("example 3: gift added after inner boxes", new int[]{7, 1, 1, 1, 0, 0, 0, -5, 0}, 2);
        check("edge: single empty box", new int[]{4, 0}, 0);
        check("edge: gifts before and after an inner box", new int[]{6, -2, 3, -1, 0, -1, 0}, 1);
        check("edge: 50000 nested boxes", deep, 49998);
        check("edge: 99998 heavy gifts in one box", heavy, 1);
    }
}
