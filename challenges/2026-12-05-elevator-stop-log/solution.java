import java.util.*;

public class solution {
    public List<String> summarizeStops(int[] floors) {
        // TODO: implement
        return new ArrayList<>();
    }

    public static void main(String[] args) {
        solution sol = new solution();
        String[] names = {
            "example 1",
            "example 2: turnaround is not shared",
            "example 3: basements, repeats and jumps",
            "edge: empty log",
            "edge: single stop",
            "edge: zigzag pairs",
            "edge: extreme floors",
        };
        int[][] floorsIn = {
            {3, 4, 5, 6, 9, 8, 7},
            {1, 2, 3, 2, 1, 1, 0},
            {-2, -1, 5, 5, 4, 2},
            {},
            {7},
            {4, 5, 4, 5},
            {10000, -10000},
        };
        String[][] expected = {
            {"3->6", "9->7"},
            {"1->3", "2->1", "1->0"},
            {"-2->-1", "5", "5->4", "2"},
            {},
            {"7"},
            {"4->5", "4->5"},
            {"10000", "-10000"},
        };

        for (int i = 0; i < names.length; i++) {
            List<String> got = sol.summarizeStops(floorsIn[i].clone());
            List<String> want = Arrays.asList(expected[i]);
            String status = want.equals(got) ? "PASS" : "FAIL";
            System.out.println("[" + status + "] " + names[i] + ": expected=" + want + " got=" + got);
        }
    }
}
