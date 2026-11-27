package main

import (
	"fmt"
	"strings"
)

// countUnbrokenCodes returns the number of distinct codes whose every non-empty prefix is in the log.
func countUnbrokenCodes(codes []string) int {
	// TODO: implement
	return -1
}

func main() {
	tallLadder := []string{}
	for k := 1; k <= 30; k++ {
		tallLadder = append(tallLadder, strings.Repeat("a", k))
	}
	for k := 2; k <= 30; k++ {
		tallLadder = append(tallLadder, strings.Repeat("b", k))
	}

	type testCase struct {
		name     string
		codes    []string
		expected int
	}
	tests := []testCase{
		{"example 1", []string{"a", "ab", "abc", "bcd", "abd", "bc", "x", "xyz"}, 5},
		{"example 2", []string{"go", "g", "go", "gone", "gon", "g"}, 4},
		{"example 3", []string{"abc", "bcd"}, 0},
		{"extra: single letter", []string{"z"}, 1},
		{"extra: gap in the middle", []string{"m", "mo", "moon", "moonlit", "mood"}, 2},
		{"extra: tall ladder plus orphan branch", tallLadder, 30},
	}
	for _, tc := range tests {
		got := countUnbrokenCodes(append([]string(nil), tc.codes...))
		status := "FAIL"
		if got == tc.expected {
			status = "PASS"
		}
		fmt.Printf("%s %s: expected=%d got=%d\n", status, tc.name, tc.expected, got)
	}
}
