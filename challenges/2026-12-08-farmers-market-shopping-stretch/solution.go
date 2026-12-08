package main

import "fmt"

func minWalkDistance(positions []int, types []int, need []int) int {
	// TODO: implement
	return 0
}

type testCase struct {
	name      string
	positions []int
	types     []int
	need      []int
	expected  int
}

func clone(a []int) []int {
	return append([]int{}, a...)
}

func main() {
	const big = 100000
	evenlySpaced := make([]int, big)
	alternatingKinds := make([]int, big)
	wideSpaced := make([]int, big)
	cyclingKinds := make([]int, big)
	for i := 0; i < big; i++ {
		evenlySpaced[i] = i * 10
		alternatingKinds[i] = i % 2
		wideSpaced[i] = i * 10000
		cyclingKinds[i] = i % 3
	}

	tests := []testCase{
		{"example 1", []int{1, 3, 4, 8, 10, 11}, []int{0, 1, 0, 2, 1, 2}, []int{1, 1, 1}, 5},
		{"example 2: duplicate positions, counts of 2", []int{0, 2, 2, 5, 6, 9, 12}, []int{1, 0, 1, 1, 0, 0, 1}, []int{2, 2}, 4},
		{"example 3: not enough kind-1 stalls", []int{5, 7, 9}, []int{0, 0, 1}, []int{1, 2}, -1},
		{"extra: empty shopping list", []int{3, 8}, []int{0, 1}, []int{0, 0}, 0},
		{"extra: everything at one mile marker", []int{4, 4, 4}, []int{2, 0, 1}, []int{1, 1, 1}, 0},
		{"extra: kind with need 0 is ignored", []int{0, 10, 20, 21}, []int{2, 0, 1, 0}, []int{1, 1, 0}, 1},
		{"extra: 100000 stalls, need every stall", evenlySpaced, alternatingKinds, []int{big / 2, big / 2}, 999990},
		{"extra: 100000 stalls, three kinds cycling", wideSpaced, cyclingKinds, []int{1, 1, 1}, 20000},
	}

	for _, tc := range tests {
		actual := minWalkDistance(clone(tc.positions), clone(tc.types), clone(tc.need))
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
