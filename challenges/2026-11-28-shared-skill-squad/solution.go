package main

import "fmt"

// maxSharedMask returns the largest bitwise AND over any choice of exactly k different robots.
func maxSharedMask(skills []int, k int) int {
	// TODO: implement
	return -1
}

func main() {
	type testCase struct {
		name     string
		skills   []int
		k        int
		expected int
	}
	tests := []testCase{
		{"example 1", []int{12, 13, 7, 15, 4}, 2, 13},
		{"example 2", []int{6, 5, 3, 7}, 3, 4},
		{"example 3", []int{8, 7, 7, 1}, 2, 7},
		{"extra: all zeros", []int{0, 0, 0}, 2, 0},
		{"extra: k equals n", []int{7, 14, 28}, 3, 4},
		{"extra: large values", []int{1000000000, 999999999, 1000000000}, 2, 1000000000},
		{"extra: single robot", []int{5}, 1, 5},
	}
	for _, tc := range tests {
		got := maxSharedMask(append([]int(nil), tc.skills...), tc.k)
		status := "FAIL"
		if got == tc.expected {
			status = "PASS"
		}
		fmt.Printf("%s %s: expected=%d got=%d\n", status, tc.name, tc.expected, got)
	}
}
