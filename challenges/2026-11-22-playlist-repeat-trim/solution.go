package main

import "fmt"

// minTrimLength returns the minimum length of one contiguous block to cut so
// that no artist appears more than cap times in what remains (see problem.md).
func minTrimLength(songs []int, cap int) int {
	// TODO: implement
	return -1
}

func main() {
	type testCase struct {
		name     string
		songs    []int
		cap      int
		expected int
	}

	big := make([]int, 100000)
	for i := range big {
		big[i] = 1000000000
	}

	tests := []testCase{
		{"example 1", []int{4, 2, 4, 3, 4, 2}, 1, 3},
		{"example 2", []int{1, 2, 3, 1, 2}, 2, 0},
		{"example 3", []int{2, 1, 2, 3, 1, 2, 1}, 1, 5},
		{"extra: single song", []int{9}, 1, 0},
		{"extra: one artist repeated", []int{5, 5, 5, 5}, 1, 3},
		{"extra: short block in the middle", []int{1, 2, 1, 3, 1, 2, 3, 3}, 2, 2},
		{"extra: large IDs", []int{1000000000, 7, 1000000000}, 1, 1},
		{"extra: 10^5 copies of one artist", big, 1, 99999},
	}

	for _, tc := range tests {
		got := minTrimLength(tc.songs, tc.cap)
		status := "FAIL"
		if got == tc.expected {
			status = "PASS"
		}
		fmt.Printf("%s %s: expected=%d got=%d\n", status, tc.name, tc.expected, got)
	}
}
