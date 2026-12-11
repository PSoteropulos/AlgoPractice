package main

import "fmt"

func firstBreak(flags string, words []string) int {
	// TODO: implement
	return 0
}

type testCase struct {
	name     string
	flags    string
	words    []string
	expected int
}

func main() {
	tests := []testCase{
		{"example 1: fully consistent", "ABAC", []string{"sail", "port", "sail", "dock"}, -1},
		{"example 2: flag reused for a new word", "ABBA", []string{"north", "south", "south", "west"}, 3},
		{"example 3: word reused by a new flag", "ABC", []string{"red", "blue", "red"}, 2},
		{"edge: single pair", "Z", []string{"zulu"}, -1},
		{"edge: more words than flags", "AA", []string{"x", "x", "y"}, 2},
		{"edge: more flags than words", "ABAB", []string{"a", "b", "a"}, 3},
		{"edge: break wins over length mismatch", "AAB", []string{"x", "y"}, 1},
		{"edge: two flags, one word", "AB", []string{"go", "go"}, 1},
	}

	for _, tc := range tests {
		actual := firstBreak(tc.flags, append([]string{}, tc.words...))
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
