import java.util.*;

public class solution {
    // Return how many different strings of all the pieces form a valid loop.
    public int countTrainLoops(int straight, int left, int right) {
        // TODO: implement
        return -1;
    }

    private static void check(String name, int straight, int left, int right, int expected) {
        int actual = new solution().countTrainLoops(straight, left, right);
        String status = actual == expected ? "PASS" : "FAIL";
        System.out.println("[" + status + "] " + name + ": expected=" + expected + " actual=" + actual);
    }

    public static void main(String[] args) {
        check("example 1: ring with repeated strings", 2, 4, 0, 3);
        check("example 2: one inward corner", 2, 5, 1, 8);
        check("example 3: closes only by reusing a cell", 0, 4, 4, 0);
        check("edge: single straight piece", 1, 0, 0, 0);
        check("edge: smallest loop, clockwise", 0, 0, 4, 1);
        check("edge: odd number of pieces", 3, 4, 0, 0);
        check("edge: curves only", 0, 8, 4, 3);
        check("edge: 18 pieces", 6, 8, 4, 25506);
    }
}
