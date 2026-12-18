package main

import "fmt"

// minLevelingCosts returns, for every window of k consecutive risers, the
// minimum total cost to level all of them to one common integer height.
func minLevelingCosts(heights []int, k int) []int64 {
	// TODO: implement
	return []int64{}
}

type testCase struct {
	name     string
	heights  []int
	k        int
	expected []int64
}

func equal(a, b []int64) bool {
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

func show(xs []int64) string {
	if len(xs) <= 10 {
		return fmt.Sprint(xs)
	}
	return fmt.Sprintf("<%d items>", len(xs))
}

func main() {
	const big = 1000000000
	rampHeights := make([]int, 100000)
	for i := range rampHeights {
		rampHeights[i] = i + 1
	}
	rampExpected := make([]int64, 50000)
	for i := range rampExpected {
		rampExpected[i] = 625025000
	}

	tests := []testCase{
		{"example 1: odd window", []int{4, 1, 7, 3, 10}, 3, []int64{6, 6, 7}},
		{"example 2: pairs", []int{5, 2, 2, 8}, 2, []int64{3, 0, 6}},
		{"example 3: even window with duplicates", []int{6, 2, 9, 2, 5, 11}, 4, []int64{11, 10, 13}},
		{"edge: k = 1 is always free", []int{3, 8, 1}, 1, []int64{0, 0, 0}},
		{"edge: already level", []int{5, 5, 5, 5}, 3, []int64{0, 0}},
		{"edge: answer needs 64 bits", []int{big, 1, big, 1, big, 1, 1}, 7, []int64{2999999997}},
		{"edge: 100000 risers, k = 50001", rampHeights, 50001, rampExpected},
	}

	for _, tc := range tests {
		actual := minLevelingCosts(tc.heights, tc.k)
		status := "FAIL"
		if equal(actual, tc.expected) {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%s actual=%s\n", status, tc.name, show(tc.expected), show(actual))
	}
}
