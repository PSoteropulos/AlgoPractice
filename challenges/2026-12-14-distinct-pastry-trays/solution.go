package main

import "fmt"

func minPastriesRemoved(counts []int) int64 {
	// TODO: implement
	return 0
}

type testCase struct {
	name     string
	counts   []int
	expected int64
}

func main() {
	big := make([]int, 100000)
	for i := range big {
		big[i] = 1_000_000_000
	}

	tests := []testCase{
		{"example 1: three equal trays", []int{3, 3, 3}, 3},
		{"example 2: two pairs of duplicates", []int{5, 2, 5, 7, 2}, 2},
		{"example 3: one tray must be emptied", []int{4, 4, 1, 1}, 2},
		{"edge: single tray", []int{1}, 0},
		{"edge: all ones collapse to one tray", []int{1, 1, 1, 1, 1}, 4},
		{"edge: already distinct", []int{9, 1, 4, 7}, 0},
		{"edge: long cascade", []int{6, 5, 5, 5, 5, 5, 5}, 15},
		{"edge: 100000 trays of 10^9 (needs 64-bit)", big, 4_999_950_000},
	}

	for _, tc := range tests {
		actual := minPastriesRemoved(append([]int{}, tc.counts...))
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
