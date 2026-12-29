import java.util.*;

public class solution {
    public int fewestMoves(String start, String[] messages) {
        // TODO: implement
        return -1;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        String longRun = "a".repeat(99999);

        Object[][] tests = {
            {"example 1", "", new String[]{"snow", "snack", "sale"}, 15},
            {"example 2: shared tiles stay on the rail", "party", new String[]{"parade", "part", "park"}, 7},
            {"example 3: already shown", "cheers", new String[]{"cheers"}, 0},
            {"edge: messages passed on the way down", "abcd", new String[]{"a", "abc", "ab"}, 3},
            {"edge: longest message is not the best finish", "winter", new String[]{"winters", "ball"}, 12},
            {"large: long strings that differ in the last tile", longRun + "a", new String[]{longRun + "b"}, 2},
        };

        for (Object[] t : tests) {
            String name = (String) t[0];
            String start = (String) t[1];
            String[] messages = ((String[]) t[2]).clone();
            int expected = (Integer) t[3];
            int actual = sol.fewestMoves(start, messages);
            String status = actual == expected ? "PASS" : "FAIL";
            System.out.println("[" + status + "] " + name + ": expected=" + expected + " actual=" + actual);
        }
    }
}
