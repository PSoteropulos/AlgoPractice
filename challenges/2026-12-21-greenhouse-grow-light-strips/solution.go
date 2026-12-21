package main

import "fmt"

// maxMinLight returns the largest possible minimum light level across all
// trays after mounting at most k strips, each covering exactly w consecutive
// trays. (Go's int is 64-bit on all common platforms.)
func maxMinLight(light []int, w int, k int) int {
	// TODO: implement
	return -1
}

type testCase struct {
	name     string
	light    []int
	w        int
	k        int
	expected int
}

func main() {
	const bigN = 99999
	uniform := make([]int, bigN)
	for i := range uniform {
		uniform[i] = 1000000000
	}
	mixed := make([]int, 100000)
	for i := range mixed {
		mixed[i] = (i * 7919) % 1000003
	}

	tests := []testCase{
		{"example 1: two separate dim trays", []int{2, 1, 4, 1, 3}, 2, 4, 3},
		{"example 2: strips cannot hang off the end", []int{5, 5, 0}, 2, 4, 4},
		{"example 3: one strip covers the whole bench", []int{3, 3, 3, 3}, 4, 2, 5},
		{"edge: no strips at all", []int{7, 1, 9}, 2, 0, 1},
		{"edge: single tray, huge k", []int{0}, 1, 1000000000, 1000000000},
		{"edge: w = 1, level the row", []int{1, 2, 3}, 1, 3, 3},
		{"edge: 99999 bright trays, w = 3 (answer > 2^31)", uniform, 3, 1000000000, 1000030000},
		{"edge: 100000 mixed trays, w = 500", mixed, 500, 1000000000, 5042973},
	}

	for _, tc := range tests {
		actual := maxMinLight(append([]int(nil), tc.light...), tc.w, tc.k)
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
