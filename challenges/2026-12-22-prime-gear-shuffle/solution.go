package main

import "fmt"

// primeGearShuffle returns [harmony, moves]: the largest reachable GCD of all
// ratios, and the fewest single-gear moves needed to reach it.
func primeGearShuffle(ratios []int) []int {
	// TODO: implement
	return []int{}
}

type testCase struct {
	name     string
	ratios   []int
	expected []int
}

func equal(a, b []int) bool {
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

func main() {
	alternating := make([]int, 100000)
	bigPrimes := make([]int, 100000)
	for i := range alternating {
		alternating[i] = 1
		if i%2 == 1 {
			alternating[i] = 720720
		}
		bigPrimes[i] = 999983
	}

	tests := []testCase{
		{"example 1: swap a 2 and a 3", []int{4, 9, 6}, []int{6, 2}},
		{"example 2: one box supplies two others", []int{8, 1, 5, 2}, []int{2, 2}},
		{"example 3: nothing can be shared", []int{7, 3, 10}, []int{1, 0}},
		{"edge: single gearbox", []int{360}, []int{360, 0}},
		{"edge: all gearboxes empty", []int{1, 1}, []int{1, 0}},
		{"edge: leftover gears, repeated prime", []int{1024, 1, 1}, []int{8, 6}},
		{"edge: 100000 boxes, half of them empty", alternating, []int{12, 150000}},
		{"edge: 100000 boxes, one large prime each", bigPrimes, []int{999983, 0}},
	}

	for _, tc := range tests {
		actual := primeGearShuffle(append([]int(nil), tc.ratios...))
		status := "FAIL"
		if equal(actual, tc.expected) {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%v actual=%v\n", status, tc.name, tc.expected, actual)
	}
}
