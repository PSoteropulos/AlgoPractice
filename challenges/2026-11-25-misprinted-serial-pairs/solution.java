import java.util.HashMap;
import java.util.Map;

public class solution {
    public long countOneOffPairs(String[] codes) {
        // TODO: implement
        return -1;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        Object[][] tests = {
            {"example 1", new String[] {"abc", "abd", "xbc", "abc"}, 4L},
            {"example 2", new String[] {"k9", "k9", "k9"}, 0L},
            {"example 3", new String[] {"aaaa", "aaab", "aaba", "abaa", "baaa", "bbbb"}, 4L},
            {"extra: single code has no pairs", new String[] {"z7q"}, 0L},
            {"extra: length-1 codes (every distinct pair is one-off)", new String[] {"a", "b", "a", "c"}, 5L},
            {"extra: duplicate copies each pair separately", new String[] {"ab", "ac", "ab", "ac", "bc"}, 6L},
        };

        for (Object[] t : tests) {
            long expected = (Long) t[2];
            long got = sol.countOneOffPairs((String[]) t[1]);
            String status = got == expected ? "PASS" : "FAIL";
            System.out.printf("%s %s: expected=%d got=%d%n", status, t[0], expected, got);
        }
    }
}
