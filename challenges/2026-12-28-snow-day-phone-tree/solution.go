package main

import "fmt"

func lastCallMinute(callerOf []int) int {
	// TODO: implement
	return -1
}

type testCase struct {
	name     string
	callerOf []int
	expected int
}

func main() {
	n := 100000
	// 0 calls n-1, n-1 calls n-2, ..., 2 calls 1
	backwardChain := make([]int, n)
	backwardChain[0] = -1
	for i := 1; i < n; i++ {
		backwardChain[i] = (i + 1) % n
	}

	tests := []testCase{
		{"example 1", []int{-1, 0, 0, 0, 0, 1, 5}, 4},
		{"example 2: callers with larger numbers", []int{-1, 4, 0, 2, 2, 0, 4}, 5},
		{"example 3: single family", []int{-1}, 0},
		{"edge: one family calls everyone", []int{-1, 0, 0, 0, 0, 0}, 5},
		{"edge: the last family called has its own list", []int{-1, 0, 0, 0, 3, 3}, 5},
		{"large: backward chain", backwardChain, 99999},
	}

	for _, tc := range tests {
		actual := lastCallMinute(append([]int{}, tc.callerOf...))
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
