package main

import "fmt"

func bestTrio(m int, tubes []int, cheers []int) int64 {
	// TODO: implement
	return 0
}

type testCase struct {
	name     string
	m        int
	tubes    []int
	cheers   []int
	expected int64
}

func main() {
	n := 200000
	// Every show but the last two uses tube 0, so any trio must include both of them.
	bigTubes := make([]int, n)
	bigCheers := make([]int, n)
	for i := 0; i < n-2; i++ {
		bigTubes[i] = (2*i + 1) % 16384
		bigCheers[i] = i + 1
	}
	bigTubes[n-2] = 4096
	bigTubes[n-1] = 8192
	bigCheers[n-2] = 1000000000
	bigCheers[n-1] = 1000000000

	tests := []testCase{
		{"example 1", 5, []int{7, 24, 1, 6, 8}, []int{10, 9, 4, 5, 6}, 18},
		{"example 2: only duets fit", 4, []int{3, 5, 6, 8}, []int{10, 20, 30, 40}, -1},
		{"example 3: identical masks clash", 6, []int{1, 2, 2, 4, 56}, []int{5, 8, 8, 1, 3}, 16},
		{"edge: fewer than three shows", 2, []int{1, 2}, []int{5, 6}, -1},
		{"edge: m = 14, answer above 32 bits", 14, []int{16383, 1, 8192, 8190}, []int{1000000000, 1000000000, 1000000000, 1000000000}, 3000000000},
		{"large: 200000 shows, m = 14", 14, bigTubes, bigCheers, 2000198656},
	}

	for _, tc := range tests {
		actual := bestTrio(tc.m, append([]int{}, tc.tubes...), append([]int{}, tc.cheers...))
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
