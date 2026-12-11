import java.util.*;

public class solution {
    public int firstBreak(String flags, String[] words) {
        // TODO: implement
        return 0;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        String[] names = {
            "example 1: fully consistent",
            "example 2: flag reused for a new word",
            "example 3: word reused by a new flag",
            "edge: single pair",
            "edge: more words than flags",
            "edge: more flags than words",
            "edge: break wins over length mismatch",
            "edge: two flags, one word",
        };
        String[] flagsIn = {"ABAC", "ABBA", "ABC", "Z", "AA", "ABAB", "AAB", "AB"};
        String[][] wordsIn = {
            {"sail", "port", "sail", "dock"},
            {"north", "south", "south", "west"},
            {"red", "blue", "red"},
            {"zulu"},
            {"x", "x", "y"},
            {"a", "b", "a"},
            {"x", "y"},
            {"go", "go"},
        };
        int[] expected = {-1, 3, 2, -1, 2, 3, 1, 1};

        for (int i = 0; i < names.length; i++) {
            int got = sol.firstBreak(flagsIn[i], wordsIn[i].clone());
            String status = got == expected[i] ? "PASS" : "FAIL";
            System.out.println("[" + status + "] " + names[i] + ": expected=" + expected[i] + " got=" + got);
        }
    }
}
