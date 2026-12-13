import java.util.*;

public class solution {
    public int minCorrections(String s, String[] words) {
        // TODO: implement
        return 0;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        String[] names = {
            "example 1: two damaged words",
            "example 2: exact split beats longest match",
            "example 3: no valid cut",
            "edge: single damaged letter",
            "edge: two damaged letters in one word",
            "edge: reuse short words",
            "edge: mix of exact and damaged",
        };
        String[] sIn = {"cqtdig", "abzde", "hello", "a", "xxt", "aaaa", "meetatdawm"};
        String[][] wordsIn = {
            {"cat", "dog"},
            {"abc", "de", "ab", "zde"},
            {"help", "lo"},
            {"b"},
            {"cat"},
            {"a", "aa"},
            {"meet", "at", "dawn", "dusk"},
        };
        int[] expected = {2, 0, -1, 1, -1, 0, 1};

        for (int i = 0; i < names.length; i++) {
            int got = sol.minCorrections(sIn[i], wordsIn[i].clone());
            String status = got == expected[i] ? "PASS" : "FAIL";
            System.out.println("[" + status + "] " + names[i] + ": expected=" + expected[i] + " got=" + got);
        }
    }
}
