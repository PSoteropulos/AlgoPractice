import java.util.*;

public class solution {
    public int countPaverLayouts(String[] patio, int maxSquares) {
        // TODO: implement
        return 0;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        String[] open6x6 = new String[6];
        Arrays.fill(open6x6, "......");

        Object[][] cases = {
            {"example 1", new String[] {"...", "..."}, 1, 5},
            {"example 2", new String[] {"....", "...."}, 1, 10},
            {"example 3: ring around a planter", new String[] {"...", ".#.", "..."}, 3, 2},
            {"extra: only planters (empty layout)", new String[] {"#"}, 0, 1},
            {"extra: single open cell", new String[] {"."}, 5, 0},
            {"extra: 2x4 with two slabs allowed", new String[] {"....", "...."}, 2, 11},
            {"extra: planters in opposite corners", new String[] {"...#", "....", "#..."}, 2, 9},
            {"extra: 6x6 bricks only", open6x6, 0, 6728},
            {"extra: 6x6 up to 2 slabs", open6x6, 2, 92460},
            {"extra: 6x6 up to 9 slabs", open6x6, 9, 205879},
        };

        for (Object[] c : cases) {
            String name = (String) c[0];
            String[] patio = (String[]) c[1];
            int maxSquares = (Integer) c[2];
            int expected = (Integer) c[3];
            int actual = sol.countPaverLayouts(patio.clone(), maxSquares);
            String status = actual == expected ? "PASS" : "FAIL";
            System.out.println("[" + status + "] " + name + ": expected=" + expected + " actual=" + actual);
        }
    }
}
