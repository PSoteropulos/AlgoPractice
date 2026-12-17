import java.util.*;

public class solution {
    // Return the indices of all critical tasks in increasing order, or an
    // empty list if the dependencies contain a cycle.
    public List<Integer> criticalTasks(int[] durations, int[][] deps) {
        // TODO: implement
        return new ArrayList<>();
    }

    private static String show(List<Integer> xs) {
        return xs.size() <= 10 ? xs.toString() : "<" + xs.size() + " items>";
    }

    private static List<Integer> listOf(int... xs) {
        List<Integer> out = new ArrayList<>();
        for (int x : xs) out.add(x);
        return out;
    }

    public static void main(String[] args) {
        int chainN = 100000;
        int[] chainDurations = new int[chainN];
        Arrays.fill(chainDurations, 1);
        int[][] chainDeps = new int[chainN - 2][]; // task 99999 stands alone
        for (int i = 0; i < chainN - 2; i++) chainDeps[i] = new int[] {i, i + 1};
        List<Integer> chainExpected = new ArrayList<>();
        for (int i = 0; i < chainN - 1; i++) chainExpected.add(i);

        Object[][] tests = {
            {"example 1: one task has slack", new int[] {3, 2, 4, 1, 2},
                new int[][] {{0, 1}, {0, 2}, {1, 3}, {2, 3}, {3, 4}}, listOf(0, 2, 3, 4)},
            {"example 2: cycle means no build", new int[] {1, 1, 1},
                new int[][] {{0, 1}, {1, 2}, {2, 0}}, listOf()},
            {"example 3: two separate critical tasks", new int[] {5, 2, 5, 1},
                new int[][] {{1, 3}}, listOf(0, 2)},
            {"edge: single task", new int[] {7}, new int[][] {}, listOf(0)},
            {"edge: tied paths are both critical", new int[] {1, 2, 2, 1},
                new int[][] {{0, 1}, {0, 2}, {1, 3}, {2, 3}}, listOf(0, 1, 2, 3)},
            {"edge: duplicate dependency", new int[] {2, 3},
                new int[][] {{0, 1}, {0, 1}}, listOf(0, 1)},
            {"edge: cycle in one part only", new int[] {1, 1, 1, 1},
                new int[][] {{0, 1}, {2, 3}, {3, 2}}, listOf()},
            {"edge: 99999-task chain plus a loner", chainDurations, chainDeps, chainExpected},
        };

        solution sol = new solution();
        for (Object[] t : tests) {
            String name = (String) t[0];
            int[] durations = (int[]) t[1];
            int[][] deps = (int[][]) t[2];
            @SuppressWarnings("unchecked")
            List<Integer> expected = (List<Integer>) t[3];
            List<Integer> actual = sol.criticalTasks(durations, deps);
            String status = expected.equals(actual) ? "PASS" : "FAIL";
            System.out.printf("[%s] %s: expected=%s actual=%s%n", status, name, show(expected), show(actual));
        }
    }
}
