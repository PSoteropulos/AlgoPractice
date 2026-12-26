package main

import "fmt"

// countTrainLoops returns how many different strings of all the pieces form a
// valid loop.
func countTrainLoops(straight int, left int, right int) int {
	// TODO: implement
	return -1
}

type testCase struct {
	name                  string
	straight, left, right int
	expected              int
}

func main() {
	tests := []testCase{
		{"example 1: ring with repeated strings", 2, 4, 0, 3},
		{"example 2: one inward corner", 2, 5, 1, 8},
		{"example 3: closes only by reusing a cell", 0, 4, 4, 0},
		{"edge: single straight piece", 1, 0, 0, 0},
		{"edge: smallest loop, clockwise", 0, 0, 4, 1},
		{"edge: odd number of pieces", 3, 4, 0, 0},
		{"edge: curves only", 0, 8, 4, 3},
		{"edge: 18 pieces", 6, 8, 4, 25506},
	}

	for _, tc := range tests {
		actual := countTrainLoops(tc.straight, tc.left, tc.right)
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
