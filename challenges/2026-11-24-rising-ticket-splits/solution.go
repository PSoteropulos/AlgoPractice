package main

import (
	"fmt"
	"reflect"
)

// risingSplits returns every way to cut s into 2+ strictly increasing pieces
// (no leading zeros), ordered by piece lengths left to right (see problem.md).
func risingSplits(s string) [][]string {
	// TODO: implement
	return [][]string{{"?"}}
}

func main() {
	type testCase struct {
		name     string
		s        string
		expected [][]string
	}

	tests := []testCase{
		{"example 1", "1234", [][]string{{"1", "2", "3", "4"}, {"1", "2", "34"}, {"1", "234"}, {"12", "34"}}},
		{"example 2", "10203", [][]string{{"10", "203"}}},
		{"example 3", "11111", [][]string{{"1", "1111"}, {"11", "111"}}},
		{"extra: single digit cannot be split", "9", [][]string{}},
		{"extra: lone zero is a valid first piece", "01", [][]string{{"0", "1"}}},
		{"extra: leading zeros block every split", "0012", [][]string{}},
		{"extra: repeated block", "100100100", [][]string{{"100", "100100"}}},
	}

	for _, tc := range tests {
		got := risingSplits(tc.s)
		if got == nil {
			got = [][]string{}
		}
		status := "FAIL"
		if reflect.DeepEqual(got, tc.expected) {
			status = "PASS"
		}
		fmt.Printf("%s %s: expected=%q got=%q\n", status, tc.name, tc.expected, got)
	}
}
