package main

import (
	"fmt"
	"strings"
)

func fewestPushes(pond []string) int {
	// TODO: implement
	return 0
}

type testCase struct {
	name     string
	pond     []string
	expected int
}

func main() {
	// Every push moves one square, so the sled has to cross the grid step by step.
	drifts := make([]string, 200)
	for r := range drifts {
		drifts[r] = strings.Repeat("*", 200)
	}
	drifts[0] = "S" + strings.Repeat("*", 199)
	drifts[199] = strings.Repeat("*", 199) + "C"

	// One long winding corridor: even rows are open, odd rows have a single gap.
	corridor := make([]string, 199)
	for r := range corridor {
		if r%2 == 0 {
			corridor[r] = strings.Repeat(".", 200)
		} else if r%4 == 1 {
			corridor[r] = strings.Repeat("#", 199) + "."
		} else {
			corridor[r] = "." + strings.Repeat("#", 199)
		}
	}
	corridor[0] = "S" + strings.Repeat(".", 199)
	corridor[198] = "C" + strings.Repeat(".", 199)

	tests := []testCase{
		{"example 1", []string{"S..OC", "..*..", "#...."}, 4},
		{"example 2: sliding across C does not count", []string{"S.C..", ".....", "..*.."}, 3},
		{"example 3: only corners are reachable", []string{"S...", "..C.", "...."}, -1},
		{"edge: C is adjacent but water lies beyond", []string{"SCO"}, -1},
		{"edge: single column", []string{"S", "*", ".", "C"}, 2},
		{"large: 200 x 200 snowdrifts", drifts, 398},
		{"large: 199 x 200 winding corridor", corridor, 199},
	}

	for _, tc := range tests {
		actual := fewestPushes(append([]string{}, tc.pond...))
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
