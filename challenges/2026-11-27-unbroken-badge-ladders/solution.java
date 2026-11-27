import java.util.ArrayList;
import java.util.List;

public class solution {
    public int countUnbrokenCodes(String[] codes) {
        // TODO: implement
        return -1;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        List<String> tall = new ArrayList<>();
        for (int k = 1; k <= 30; k++) tall.add("a".repeat(k));
        for (int k = 2; k <= 30; k++) tall.add("b".repeat(k));
        String[] tallLadder = tall.toArray(new String[0]);

        String[] names = {
            "example 1",
            "example 2",
            "example 3",
            "extra: single letter",
            "extra: gap in the middle",
            "extra: tall ladder plus orphan branch",
        };
        String[][] inputs = {
            {"a", "ab", "abc", "bcd", "abd", "bc", "x", "xyz"},
            {"go", "g", "go", "gone", "gon", "g"},
            {"abc", "bcd"},
            {"z"},
            {"m", "mo", "moon", "moonlit", "mood"},
            tallLadder,
        };
        int[] expected = {5, 4, 0, 1, 2, 30};

        for (int i = 0; i < names.length; i++) {
            int got = sol.countUnbrokenCodes(inputs[i].clone());
            String status = got == expected[i] ? "PASS" : "FAIL";
            System.out.println(status + " " + names[i] + ": expected=" + expected[i] + " got=" + got);
        }
    }
}
