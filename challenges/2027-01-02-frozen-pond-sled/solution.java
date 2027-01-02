import java.util.*;

public class solution {
    public int fewestPushes(String[] pond) {
        // TODO: implement
        return 0;
    }

    public static void main(String[] args) {
        solution sol = new solution();

        // Every push moves one square, so the sled has to cross the grid step by step.
        String[] drifts = new String[200];
        Arrays.fill(drifts, "*".repeat(200));
        drifts[0] = "S" + "*".repeat(199);
        drifts[199] = "*".repeat(199) + "C";

        // One long winding corridor: even rows are open, odd rows have a single gap.
        String[] corridor = new String[199];
        for (int r = 0; r < 199; r++) {
            if (r % 2 == 0) {
                corridor[r] = ".".repeat(200);
            } else if (r % 4 == 1) {
                corridor[r] = "#".repeat(199) + ".";
            } else {
                corridor[r] = "." + "#".repeat(199);
            }
        }
        corridor[0] = "S" + ".".repeat(199);
        corridor[198] = "C" + ".".repeat(199);

        Object[][] tests = {
            {"example 1", new String[]{"S..OC", "..*..", "#...."}, 4},
            {"example 2: sliding across C does not count", new String[]{"S.C..", ".....", "..*.."}, 3},
            {"example 3: only corners are reachable", new String[]{"S...", "..C.", "...."}, -1},
            {"edge: C is adjacent but water lies beyond", new String[]{"SCO"}, -1},
            {"edge: single column", new String[]{"S", "*", ".", "C"}, 2},
            {"large: 200 x 200 snowdrifts", drifts, 398},
            {"large: 199 x 200 winding corridor", corridor, 199},
        };

        for (Object[] t : tests) {
            String name = (String) t[0];
            String[] pond = ((String[]) t[1]).clone();
            int expected = (Integer) t[2];
            int actual = sol.fewestPushes(pond);
            String status = actual == expected ? "PASS" : "FAIL";
            System.out.println("[" + status + "] " + name + ": expected=" + expected + " actual=" + actual);
        }
    }
}
