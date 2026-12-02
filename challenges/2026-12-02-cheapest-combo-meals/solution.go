package main

import "fmt"

func cheapestCombos(mains []int, sides []int, k int) []int {
	// TODO: implement
	return []int{}
}

func equalInts(a, b []int) bool {
	if len(a) != len(b) {
		return false
	}
	for i := range a {
		if a[i] != b[i] {
			return false
		}
	}
	return true
}

type testCase struct {
	name     string
	mains    []int
	sides    []int
	k        int
	expected []int
}

func main() {
	tests := []testCase{
		{"example 1", []int{3, 8, 12}, []int{2, 4, 9}, 4, []int{5, 7, 10, 12}},
		{"example 2: duplicate main prices are separate combos", []int{5, 1, 1}, []int{2, 6}, 3, []int{3, 3, 7}},
		{"example 3: k exceeds number of combos", []int{10}, []int{4, 1}, 5, []int{11, 14}},
		{"edge: one main, one side, k = 1", []int{7}, []int{7}, 1, []int{14}},
		{"edge: every price equal, k = all combos", []int{2, 2}, []int{3, 3, 3}, 6, []int{5, 5, 5, 5, 5, 5}},
		{"edge: cheap main dominates the first picks", []int{100, 1}, []int{5, 3, 1, 4, 2}, 6, []int{2, 3, 4, 5, 6, 101}},
	}

	for _, tc := range tests {
		actual := cheapestCombos(append([]int{}, tc.mains...), append([]int{}, tc.sides...), tc.k)
		status := "FAIL"
		if equalInts(actual, tc.expected) {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%v actual=%v\n", status, tc.name, tc.expected, actual)
	}
}
