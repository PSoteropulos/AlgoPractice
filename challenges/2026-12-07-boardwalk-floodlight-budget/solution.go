package main

import "fmt"

func minLightingCost(n int, lights [][]int) int64 {
	// TODO: implement
	return 0
}

type testCase struct {
	name     string
	n        int
	lights   [][]int
	expected int64
}

func main() {
	const big = 100000
	singlesPlusWide := make([][]int, 0, big+1)
	priceySingles := make([][]int, 0, big)
	pairsPlusWide := make([][]int, 0, big+1)
	for i := 0; i < big; i++ {
		singlesPlusWide = append(singlesPlusWide, []int{i, i, 1})
		priceySingles = append(priceySingles, []int{i, i, 1000000000})
		end := i + 1
		if end > big-1 {
			end = big - 1
		}
		pairsPlusWide = append(pairsPlusWide, []int{i, end, 1})
	}
	singlesPlusWide = append(singlesPlusWide, []int{0, big - 1, 1000000000})
	pairsPlusWide = append(pairsPlusWide, []int{0, big - 1, 60000})

	tests := []testCase{
		{"example 1", 7, [][]int{{0, 3, 5}, {4, 6, 5}, {0, 1, 2}, {2, 5, 4}, {6, 6, 1}, {1, 4, 3}}, 7},
		{"example 2: stall 2 never lit", 5, [][]int{{0, 1, 3}, {3, 4, 2}, {1, 1, 1}}, -1},
		{"example 3: overlap is cheapest", 4, [][]int{{0, 2, 3}, {1, 3, 3}, {0, 1, 4}, {2, 3, 4}, {3, 3, 5}}, 6},
		{"extra: single stall, pick cheaper duplicate", 1, [][]int{{0, 0, 7}, {0, 0, 3}}, 3},
		{"extra: stall 0 never lit", 3, [][]int{{1, 2, 1}}, -1},
		{"extra: 100000 cheap singles beat one wide light", big, singlesPlusWide, 100000},
		{"extra: 100000 singles at 10^9 each (64-bit total)", big, priceySingles, 100000000000000},
		{"extra: 100000 overlapping pairs vs one wide light", big, pairsPlusWide, 50000},
	}

	for _, tc := range tests {
		copied := make([][]int, len(tc.lights))
		for i, l := range tc.lights {
			copied[i] = append([]int{}, l...)
		}
		actual := minLightingCost(tc.n, copied)
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
