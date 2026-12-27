package main

import "fmt"

func countCleanRuns(designs []int, k int) int64 {
	// TODO: implement
	return -1
}

type testCase struct {
	name     string
	designs  []int
	k        int
	expected int64
}

func main() {
	n := 200000
	half := n / 2
	oneDesign := make([]int, n)
	manyDesigns := make([]int, n)
	for i := 0; i < n; i++ {
		oneDesign[i] = 5
		manyDesigns[i] = i%half + 1
	}

	tests := []testCase{
		{"example 1", []int{4, 4, 7, 7, 4, 4}, 2, 7},
		{"example 2", []int{1, 2, 1, 2, 2, 1, 1}, 3, 2},
		{"example 3: one design never fills a box", []int{6, 1, 6, 1, 6}, 3, 0},
		{"edge: k = 1, every run is clean", []int{9, 1000000000, 9}, 1, 6},
		{"edge: 1 ^ 2 ^ 3 == 0 but nothing pairs up", []int{1, 2, 3}, 2, 0},
		{"large: one design, answer above 32 bits", oneDesign, 2, 10000000000},
		{"large: 100000 designs, each twice", manyDesigns, 2, 1},
	}

	for _, tc := range tests {
		actual := countCleanRuns(append([]int{}, tc.designs...), tc.k)
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
