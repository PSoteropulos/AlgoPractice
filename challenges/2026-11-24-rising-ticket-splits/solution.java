import java.util.ArrayList;
import java.util.List;

public class solution {
    public List<List<String>> risingSplits(String s) {
        // TODO: implement
        List<List<String>> result = new ArrayList<>();
        result.add(new ArrayList<>(List.of("?")));
        return result;
    }

    public static void main(String[] args) {
        solution sol = new solution();
        Object[][] tests = {
            {"example 1", "1234", List.of(List.of("1", "2", "3", "4"), List.of("1", "2", "34"), List.of("1", "234"), List.of("12", "34"))},
            {"example 2", "10203", List.of(List.of("10", "203"))},
            {"example 3", "11111", List.of(List.of("1", "1111"), List.of("11", "111"))},
            {"extra: single digit cannot be split", "9", List.of()},
            {"extra: lone zero is a valid first piece", "01", List.of(List.of("0", "1"))},
            {"extra: leading zeros block every split", "0012", List.of()},
            {"extra: repeated block", "100100100", List.of(List.of("100", "100100"))},
        };

        for (Object[] t : tests) {
            @SuppressWarnings("unchecked")
            List<List<String>> expected = (List<List<String>>) t[2];
            List<List<String>> got = sol.risingSplits((String) t[1]);
            String status = expected.equals(got) ? "PASS" : "FAIL";
            System.out.printf("%s %s: expected=%s got=%s%n", status, t[0], expected, got);
        }
    }
}
