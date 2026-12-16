package main

import "fmt"

const mod = 1_000_000_007

// totalInterference returns the sum of codes[i] XOR codes[j] over all pairs
// i < j with j - i <= k, modulo 10^9 + 7.
func totalInterference(codes []int, k int) int {
	// TODO: implement
	return 0
}

type testCase struct {
	name     string
	codes    []int
	k        int
	expected int
}

func main() {
	full := (1 << 30) - 1
	alternating := make([]int, 100000)
	for i := range alternating {
		if i%2 == 1 {
			alternating[i] = full
		}
	}

	tests := []testCase{
		{"example 1: only pairs within 2 positions", []int{4, 7, 1, 4}, 2, 22},
		{"example 2: identical codes", []int{9, 9, 9}, 2, 0},
		{"example 3: k larger than the row", []int{1, 2, 3, 4, 5}, 10, 42},
		{"edge: single locker", []int{6}, 1, 0},
		{"edge: same-parity distances cancel", []int{0, 8, 0, 8, 0}, 3, 48},
		{"edge: 100000 alternating, neighbors only", alternating, 1, 107806566},
		{"edge: 100000 alternating, all pairs (needs modulo)", alternating, 100000, 709518234},
	}

	for _, tc := range tests {
		actual := totalInterference(tc.codes, tc.k)
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
