public class solution {
    public int minStampPurchases(int[] stamps, int[] shop, int target) {
        // TODO: implement
        return -1;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        String[] names = {
            "example 1",
            "example 2",
            "example 3",
            "extra: drawer already enough",
            "extra: drawer stamp too big",
            "extra: large target",
        };
        int[][] stampsIn = {
            {1, 3},
            {},
            {2, 6},
            {1, 2, 4},
            {5},
            {},
        };
        int[][] shopIn = {
            {2, 5},
            {1, 4},
            {3},
            {7},
            {1},
            {1, 3},
        };
        int[] targets = {10, 20, 5, 7, 1, 1000000000};
        int[] expected = {2, 8, -1, 0, 1, 333333335};

        for (int i = 0; i < names.length; i++) {
            int got = sol.minStampPurchases(stampsIn[i].clone(), shopIn[i].clone(), targets[i]);
            String status = got == expected[i] ? "PASS" : "FAIL";
            System.out.println(status + " " + names[i] + ": expected=" + expected[i] + " got=" + got);
        }
    }
}
