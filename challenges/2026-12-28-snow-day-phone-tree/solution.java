import java.util.*;

public class solution {
    public int lastCallMinute(int[] callerOf) {
        // TODO: implement
        return -1;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        int n = 100000;
        // 0 calls n-1, n-1 calls n-2, ..., 2 calls 1
        int[] backwardChain = new int[n];
        backwardChain[0] = -1;
        for (int i = 1; i < n; i++) backwardChain[i] = (i + 1) % n;

        Object[][] tests = {
            {"example 1", new int[]{-1, 0, 0, 0, 0, 1, 5}, 4},
            {"example 2: callers with larger numbers", new int[]{-1, 4, 0, 2, 2, 0, 4}, 5},
            {"example 3: single family", new int[]{-1}, 0},
            {"edge: one family calls everyone", new int[]{-1, 0, 0, 0, 0, 0}, 5},
            {"edge: the last family called has its own list", new int[]{-1, 0, 0, 0, 3, 3}, 5},
            {"large: backward chain", backwardChain, 99999},
        };

        for (Object[] t : tests) {
            String name = (String) t[0];
            int[] callerOf = ((int[]) t[1]).clone();
            int expected = (Integer) t[2];
            int actual = sol.lastCallMinute(callerOf);
            String status = actual == expected ? "PASS" : "FAIL";
            System.out.println("[" + status + "] " + name + ": expected=" + expected + " actual=" + actual);
        }
    }
}
