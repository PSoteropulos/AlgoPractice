package main

import "fmt"

// countOneOffPairs returns the number of index pairs (i, j), i < j, whose
// codes differ in exactly one position (see problem.md).
func countOneOffPairs(codes []string) int64 {
	// TODO: implement
	return -1
}

func main() {
	type testCase struct {
		name     string
		codes    []string
		expected int64
	}

	tests := []testCase{
		{"example 1", []string{"abc", "abd", "xbc", "abc"}, 4},
		{"example 2", []string{"k9", "k9", "k9"}, 0},
		{"example 3", []string{"aaaa", "aaab", "aaba", "abaa", "baaa", "bbbb"}, 4},
		{"extra: single code has no pairs", []string{"z7q"}, 0},
		{"extra: length-1 codes (every distinct pair is one-off)", []string{"a", "b", "a", "c"}, 5},
		{"extra: duplicate copies each pair separately", []string{"ab", "ac", "ab", "ac", "bc"}, 6},
	}

	for _, tc := range tests {
		got := countOneOffPairs(tc.codes)
		status := "FAIL"
		if got == tc.expected {
			status = "PASS"
		}
		fmt.Printf("%s %s: expected=%d got=%d\n", status, tc.name, tc.expected, got)
	}
}
