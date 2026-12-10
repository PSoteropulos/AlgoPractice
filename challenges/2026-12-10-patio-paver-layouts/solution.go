package main

import "fmt"

func countPaverLayouts(patio []string, maxSquares int) int {
	// TODO: implement
	return 0
}

type testCase struct {
	name       string
	patio      []string
	maxSquares int
	expected   int
}

func main() {
	open6x6 := []string{"......", "......", "......", "......", "......", "......"}

	tests := []testCase{
		{"example 1", []string{"...", "..."}, 1, 5},
		{"example 2", []string{"....", "...."}, 1, 10},
		{"example 3: ring around a planter", []string{"...", ".#.", "..."}, 3, 2},
		{"extra: only planters (empty layout)", []string{"#"}, 0, 1},
		{"extra: single open cell", []string{"."}, 5, 0},
		{"extra: 2x4 with two slabs allowed", []string{"....", "...."}, 2, 11},
		{"extra: planters in opposite corners", []string{"...#", "....", "#..."}, 2, 9},
		{"extra: 6x6 bricks only", open6x6, 0, 6728},
		{"extra: 6x6 up to 2 slabs", open6x6, 2, 92460},
		{"extra: 6x6 up to 9 slabs", open6x6, 9, 205879},
	}

	for _, tc := range tests {
		actual := countPaverLayouts(append([]string{}, tc.patio...), tc.maxSquares)
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
