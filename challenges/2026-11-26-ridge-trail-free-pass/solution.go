package main

import "fmt"

// bestHike returns the maximum score of a downhill hike using at most one free pass.
func bestHike(parent []int, values []int) int {
	// TODO: implement
	return -1
}

func main() {
	bigN := 100000
	chainParent := make([]int, bigN)
	chainValues := make([]int, bigN)
	for i := 0; i < bigN; i++ {
		chainParent[i] = i - 1
		chainValues[i] = 1
	}
	chainValues[50000] = -10000

	type testCase struct {
		name     string
		parent   []int
		values   []int
		expected int
	}
	tests := []testCase{
		{"example 1", []int{-1, 0, 0, 1, 1, 2, 5}, []int{3, -2, 4, -10, 5, -6, 8}, 15},
		{"example 2", []int{-1, 0, 1}, []int{-5, -1, -7}, 0},
		{"example 3", []int{-1, 2, 3, 4, 0}, []int{6, 9, -5, 4, -5}, 14},
		{"extra: single positive", []int{-1}, []int{7}, 7},
		{"extra: single negative", []int{-1}, []int{-3}, 0},
		{"extra: skip the bad summit", []int{-1, 0, 1, 1, 3}, []int{-100, 4, 9, -7, 10}, 14},
		{"extra: long chain", chainParent, chainValues, 99999},
	}
	for _, tc := range tests {
		got := bestHike(tc.parent, tc.values)
		status := "FAIL"
		if got == tc.expected {
			status = "PASS"
		}
		fmt.Printf("%s %s: expected=%d got=%d\n", status, tc.name, tc.expected, got)
	}
}
