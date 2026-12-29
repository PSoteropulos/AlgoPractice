package main

import (
	"fmt"
	"strings"
)

func fewestMoves(start string, messages []string) int {
	// TODO: implement
	return -1
}

type testCase struct {
	name     string
	start    string
	messages []string
	expected int
}

func main() {
	longRun := strings.Repeat("a", 99999)

	tests := []testCase{
		{"example 1", "", []string{"snow", "snack", "sale"}, 15},
		{"example 2: shared tiles stay on the rail", "party", []string{"parade", "part", "park"}, 7},
		{"example 3: already shown", "cheers", []string{"cheers"}, 0},
		{"edge: messages passed on the way down", "abcd", []string{"a", "abc", "ab"}, 3},
		{"edge: longest message is not the best finish", "winter", []string{"winters", "ball"}, 12},
		{"large: long strings that differ in the last tile", longRun + "a", []string{longRun + "b"}, 2},
	}

	for _, tc := range tests {
		actual := fewestMoves(tc.start, append([]string{}, tc.messages...))
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
