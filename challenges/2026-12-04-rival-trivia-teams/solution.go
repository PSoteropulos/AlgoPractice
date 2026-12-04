package main

import "fmt"

func rejectedClues(n int, clues [][]int) []int {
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

func copyClues(clues [][]int) [][]int {
	out := make([][]int, len(clues))
	for i, c := range clues {
		out[i] = append([]int{}, c...)
	}
	return out
}

type testCase struct {
	name     string
	n        int
	clues    [][]int
	expected []int
}

func main() {
	tests := []testCase{
		{"example 1", 4, [][]int{{0, 1, 1}, {1, 2, 1}, {0, 2, 0}, {2, 3, 1}, {0, 3, 0}}, []int{4}},
		{"example 2: rejected clue is forgotten", 3, [][]int{{0, 1, 1}, {1, 2, 1}, {2, 0, 1}, {0, 2, 0}}, []int{2}},
		{"example 3: self-referencing and repeated clues", 5,
			[][]int{{3, 3, 1}, {0, 4, 0}, {4, 0, 1}, {1, 2, 1}, {2, 1, 1}, {3, 3, 0}}, []int{0, 2}},
		{"edge: no clues at all", 3, [][]int{}, []int{}},
		{"edge: contradiction right after a same-team clue", 3, [][]int{{0, 1, 0}, {0, 1, 1}, {1, 2, 1}, {0, 2, 1}}, []int{1}},
		{"edge: parity carried across merged groups", 6,
			[][]int{{0, 1, 1}, {2, 3, 1}, {4, 5, 0}, {1, 3, 0}, {0, 2, 0}, {5, 0, 1}, {4, 1, 1}, {2, 5, 0}}, []int{6, 7}},
	}

	for _, tc := range tests {
		actual := rejectedClues(tc.n, copyClues(tc.clues))
		status := "FAIL"
		if equalInts(actual, tc.expected) {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%v actual=%v\n", status, tc.name, tc.expected, actual)
	}
}
