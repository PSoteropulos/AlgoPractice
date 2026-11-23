package main

import "fmt"

// largestPlotArea returns the largest area of an axis-aligned rectangle of
// cells, all with fertility >= threshold (see problem.md).
func largestPlotArea(fertility [][]int, threshold int) int {
	// TODO: implement
	return -1
}

func main() {
	type testCase struct {
		name      string
		grid      [][]int
		threshold int
		expected  int
	}

	full := make([][]int, 200)
	for r := range full {
		full[r] = make([]int, 200)
		for c := range full[r] {
			full[r][c] = 10000
		}
	}
	checker := make([][]int, 5)
	for r := range checker {
		checker[r] = make([]int, 6)
		for c := range checker[r] {
			checker[r][c] = (r + c) % 2
		}
	}

	tests := []testCase{
		{"example 1", [][]int{{5, 3, 1, 4}, {4, 6, 7, 3}, {2, 5, 8, 9}}, 3, 6},
		{"example 2", [][]int{{2, 7}, {9, 1}}, 10, 0},
		{"example 3", [][]int{{4, 4, 4, 4, 0, 4}, {0, 4, 4, 4, 4, 4}, {4, 4, 4, 4, 4, 0}}, 4, 9},
		{"extra: single cell passes", [][]int{{7}}, 7, 1},
		{"extra: single cell fails", [][]int{{6}}, 7, 0},
		{"extra: threshold 0 accepts all", [][]int{{0, 0, 0}, {0, 0, 0}}, 0, 6},
		{"extra: checkerboard", checker, 1, 1},
		{"extra: staircase", [][]int{{1, 0, 1, 1, 1}, {1, 1, 1, 1, 0}, {1, 1, 1, 0, 1}, {1, 1, 0, 1, 1}}, 1, 6},
		{"extra: 200x200 all usable", full, 10000, 40000},
	}

	for _, tc := range tests {
		got := largestPlotArea(tc.grid, tc.threshold)
		status := "FAIL"
		if got == tc.expected {
			status = "PASS"
		}
		fmt.Printf("%s %s: expected=%d got=%d\n", status, tc.name, tc.expected, got)
	}
}
