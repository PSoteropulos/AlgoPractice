import java.util.*;

public class solution {
    // Return {anaCount, benCount}: how many segments each neighbor shovels
    // when Ana works from the west end and Ben from the east end.
    public int[] shovelSplit(int[] snow, int anaSpeed, int benSpeed) {
        // TODO: implement
        return new int[]{0, 0};
    }

    private static void check(String name, int[] snow, int anaSpeed, int benSpeed, int[] expected) {
        int[] actual = new solution().shovelSplit(snow.clone(), anaSpeed, benSpeed);
        String status = Arrays.equals(actual, expected) ? "PASS" : "FAIL";
        System.out.println("[" + status + "] " + name + ": expected=" + Arrays.toString(expected)
            + " actual=" + Arrays.toString(actual));
    }

    public static void main(String[] args) {
        int[] big = new int[100000];
        Arrays.fill(big, 10000);
        int[] tenOnesThenTen = {1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 10};

        check("example 1: equal speeds", new int[]{2, 4, 1, 3, 2}, 1, 1, new int[]{2, 3});
        check("example 2: Ben twice as fast", new int[]{3, 3, 3, 3, 3, 3}, 1, 2, new int[]{2, 4});
        check("example 3: last segment tie goes to Ana", new int[]{1, 2, 1}, 1, 1, new int[]{2, 1});
        check("edge: single segment", new int[]{5}, 3, 7, new int[]{1, 0});
        check("edge: tie in the middle, then more work", tenOnesThenTen, 1, 2, new int[]{7, 4});
        check("edge: exact tie that floats get wrong", new int[]{1, 1, 1, 1, 3}, 10, 10, new int[]{4, 1});
        check("edge: 100000 segments, needs 64-bit compare", big, 100, 99, new int[]{50251, 49749});
    }
}
