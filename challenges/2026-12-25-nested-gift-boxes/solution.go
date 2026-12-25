package main

import "fmt"

// countOverstuffed returns how many boxes have contents weighing strictly
// more than the box itself.
func countOverstuffed(log []int) int {
	// TODO: implement
	return -1
}

type testCase struct {
	name     string
	log      []int
	expected int
}

func main() {
	n := 100000
	deep := make([]int, n)
	heavy := make([]int, n)
	for i := 0; i < n; i++ {
		if i < n/2 {
			deep[i] = 1
		}
		heavy[i] = -10000
	}
	heavy[0], heavy[n-1] = 10000, 0

	tests := []testCase{
		{"example 1: inner box weight counts", []int{10, -3, 4, -6, 0, 0}, 2},
		{"example 2: ties and separate boxes", []int{5, -5, 0, 9, 3, 0, 2, -4, 0, 0}, 1},
		{"example 3: gift added after inner boxes", []int{7, 1, 1, 1, 0, 0, 0, -5, 0}, 2},
		{"edge: single empty box", []int{4, 0}, 0},
		{"edge: gifts before and after an inner box", []int{6, -2, 3, -1, 0, -1, 0}, 1},
		{"edge: 50000 nested boxes", deep, 49998},
		{"edge: 99998 heavy gifts in one box", heavy, 1},
	}

	for _, tc := range tests {
		log := append([]int(nil), tc.log...)
		actual := countOverstuffed(log)
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
