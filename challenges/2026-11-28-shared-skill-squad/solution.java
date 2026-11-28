public class solution {
    public int maxSharedMask(int[] skills, int k) {
        // TODO: implement
        return -1;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        String[] names = {
            "example 1",
            "example 2",
            "example 3",
            "extra: all zeros",
            "extra: k equals n",
            "extra: large values",
            "extra: single robot",
        };
        int[][] inputs = {
            {12, 13, 7, 15, 4},
            {6, 5, 3, 7},
            {8, 7, 7, 1},
            {0, 0, 0},
            {7, 14, 28},
            {1000000000, 999999999, 1000000000},
            {5},
        };
        int[] ks = {2, 3, 2, 2, 3, 2, 1};
        int[] expected = {13, 4, 7, 0, 4, 1000000000, 5};

        for (int i = 0; i < names.length; i++) {
            int got = sol.maxSharedMask(inputs[i].clone(), ks[i]);
            String status = got == expected[i] ? "PASS" : "FAIL";
            System.out.println(status + " " + names[i] + ": expected=" + expected[i] + " got=" + got);
        }
    }
}
