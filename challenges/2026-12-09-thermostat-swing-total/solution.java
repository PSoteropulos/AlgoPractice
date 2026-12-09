import java.util.*;

public class solution {
    public long totalSwing(int[] readings) {
        // TODO: implement
        return 0;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        final int N = 100000;
        int[] sawtooth = new int[N];
        int[] ramps = new int[N];
        for (int i = 0; i < N; i++) {
            sawtooth[i] = (i % 2 == 0) ? 0 : 10000;
            ramps[i] = i % 10001;
        }

        Object[][] cases = {
            {"example 1", new int[] {3, 1, 4}, 8L},
            {"example 2: repeated readings", new int[] {9, 7, 7, 3}, 18L},
            {"example 3: all equal", new int[] {5, 5, 5}, 0L},
            {"extra: single reading", new int[] {42}, 0L},
            {"extra: strictly increasing", new int[] {1, 2, 3, 4, 5}, 20L},
            {"extra: alternating with ties", new int[] {6, 1, 6, 1, 6}, 50L},
            {"extra: 100000 readings, 0/10000 sawtooth", sawtooth, 49999500000000L},
            {"extra: 100000 readings, repeating ramps", ramps, 46666666649880L},
        };

        for (Object[] c : cases) {
            String name = (String) c[0];
            int[] readings = (int[]) c[1];
            long expected = (Long) c[2];
            long actual = sol.totalSwing(readings.clone());
            String status = actual == expected ? "PASS" : "FAIL";
            System.out.println("[" + status + "] " + name + ": expected=" + expected + " actual=" + actual);
        }
    }
}
