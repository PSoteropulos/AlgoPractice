package main

import "fmt"

func minSparklers(cheer []int) int64 {
	// TODO: implement
	return 0
}

type testCase struct {
	name     string
	cheer    []int
	expected int64
}

func main() {
	const n = 100000
	big := make([]int, n)
	for i := range big {
		big[i] = (i + 40000) % n
	}

	tests := []testCase{
		{"example 1: wrap-around neighbor matters", []int{2, 4, 3, 1}, 8},
		{"example 2: everyone ties", []int{5, 5, 5, 5}, 4},
		{"example 3: ties next to climbs", []int{1, 3, 3, 2, 2, 4}, 9},
		{"edge: smallest table", []int{0, 7, 7}, 5},
		{"edge: climb crosses the wrap", []int{3, 4, 5, 1, 2}, 15},
		{"edge: descent crosses the wrap", []int{2, 1, 5, 4, 3}, 15},
		{"edge: 100000-guest climb (needs 64-bit)", big, 5_000_050_000},
	}

	for _, tc := range tests {
		actual := minSparklers(append([]int{}, tc.cheer...))
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
