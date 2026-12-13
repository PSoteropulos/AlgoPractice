package main

import "fmt"

func minCorrections(s string, words []string) int {
	// TODO: implement
	return 0
}

type testCase struct {
	name     string
	s        string
	words    []string
	expected int
}

func main() {
	tests := []testCase{
		{"example 1: two damaged words", "cqtdig", []string{"cat", "dog"}, 2},
		{"example 2: exact split beats longest match", "abzde", []string{"abc", "de", "ab", "zde"}, 0},
		{"example 3: no valid cut", "hello", []string{"help", "lo"}, -1},
		{"edge: single damaged letter", "a", []string{"b"}, 1},
		{"edge: two damaged letters in one word", "xxt", []string{"cat"}, -1},
		{"edge: reuse short words", "aaaa", []string{"a", "aa"}, 0},
		{"edge: mix of exact and damaged", "meetatdawm", []string{"meet", "at", "dawn", "dusk"}, 1},
	}

	for _, tc := range tests {
		actual := minCorrections(tc.s, append([]string{}, tc.words...))
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
