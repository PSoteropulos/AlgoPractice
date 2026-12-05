package main

import "fmt"

func summarizeStops(floors []int) []string {
	// TODO: implement
	return []string{}
}

func equalStrings(a, b []string) bool {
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
	floors   []int
	expected []string
}

func main() {
	tests := []testCase{
		{"example 1", []int{3, 4, 5, 6, 9, 8, 7}, []string{"3->6", "9->7"}},
		{"example 2: turnaround is not shared", []int{1, 2, 3, 2, 1, 1, 0}, []string{"1->3", "2->1", "1->0"}},
		{"example 3: basements, repeats and jumps", []int{-2, -1, 5, 5, 4, 2}, []string{"-2->-1", "5", "5->4", "2"}},
		{"edge: empty log", []int{}, []string{}},
		{"edge: single stop", []int{7}, []string{"7"}},
		{"edge: zigzag pairs", []int{4, 5, 4, 5}, []string{"4->5", "4->5"}},
		{"edge: extreme floors", []int{10000, -10000}, []string{"10000", "-10000"}},
	}

	for _, tc := range tests {
		actual := summarizeStops(append([]int{}, tc.floors...))
		status := "FAIL"
		if equalStrings(actual, tc.expected) {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%q actual=%q\n", status, tc.name, tc.expected, actual)
	}
}
