public class solution {
    // Return the minimum total minutes to pack every gift in order,
    // starting with the counter set up for paper.
    public int minPackingTime(int[] paper, int[] bag, int switchTime) {
        // TODO: implement
        return 0;
    }

    private static void check(String name, int[] paper, int[] bag, int switchTime, int expected) {
        int actual = new solution().minPackingTime(paper.clone(), bag.clone(), switchTime);
        String status = actual == expected ? "PASS" : "FAIL";
        System.out.println("[" + status + "] " + name + ": expected=" + expected + " actual=" + actual);
    }

    public static void main(String[] args) {
        int n = 100000;
        int[] bigPaper = new int[n];
        int[] bigBag = new int[n];
        for (int i = 0; i < n; i++) {
            bigPaper[i] = i % 2 == 0 ? 10000 : 1;
            bigBag[i] = i % 2 == 0 ? 1 : 10000;
        }

        check("example 1: switch there and back", new int[]{4, 9, 8, 3}, new int[]{6, 2, 3, 7}, 3, 18);
        check("example 2: switching never pays off", new int[]{5, 5, 5}, new int[]{3, 4, 4}, 5, 15);
        check("example 3: switch pays off over time", new int[]{6, 6, 6}, new int[]{4, 4, 4}, 5, 17);
        check("edge: single gift, switch first", new int[]{10}, new int[]{1}, 6, 7);
        check("edge: free switching", new int[]{3, 8, 2, 9}, new int[]{5, 1, 7, 4}, 0, 10);
        check("edge: stay in bags through a slow gift", new int[]{9, 9, 3, 9, 9}, new int[]{1, 1, 5, 1, 1}, 4, 13);
        check("edge: 100000 gifts", bigPaper, bigBag, 10000, 500050000);
    }
}
