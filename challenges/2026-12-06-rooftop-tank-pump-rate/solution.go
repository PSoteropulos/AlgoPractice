package main

import "fmt"

func minPumpRate(capacity int, initial int, demand []int) int {
	// TODO: implement
	return 0
}

type testCase struct {
	name     string
	capacity int
	initial  int
	demand   []int
	expected int
}

func main() {
	const n = 100000
	alternatingSmall := make([]int, n)
	alternatingLarge := make([]int, n)
	allFull := make([]int, n)
	for i := 0; i < n; i++ {
		if i%2 == 0 {
			alternatingSmall[i] = 0
			alternatingLarge[i] = 1000000000
		} else {
			alternatingSmall[i] = 10
			alternatingLarge[i] = 0
		}
		allFull[i] = 1000000000
	}

	tests := []testCase{
		{"example 1", 10, 2, []int{5, 3, 8, 2}, 5},
		{"example 2: spill forces a higher rate", 8, 0, []int{0, 0, 0, 7, 7}, 6},
		{"example 3: one hour exceeds capacity", 5, 5, []int{1, 6}, -1},
		{"extra: initial water is enough, rate 0", 10, 9, []int{3, 0, 4, 2}, 0},
		{"extra: single hour, nothing used", 1, 0, []int{0}, 0},
		{"extra: 100000 hours alternating 0 and 10, capacity 10", 10, 0, alternatingSmall, 5},
		{"extra: 100000 hours, large values", 1000000000, 1000000000, alternatingLarge, 500000000},
		{"extra: 100000 hours each needing a full tank", 1000000000, 0, allFull, 1000000000},
	}

	for _, tc := range tests {
		actual := minPumpRate(tc.capacity, tc.initial, append([]int{}, tc.demand...))
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
