package main

import "fmt"

// minPackingTime returns the minimum total minutes to pack every gift in
// order, starting with the counter set up for paper.
func minPackingTime(paper []int, bag []int, switchTime int) int {
	// TODO: implement
	return 0
}

type testCase struct {
	name       string
	paper      []int
	bag        []int
	switchTime int
	expected   int
}

func main() {
	n := 100000
	bigPaper := make([]int, n)
	bigBag := make([]int, n)
	for i := 0; i < n; i++ {
		if i%2 == 0 {
			bigPaper[i], bigBag[i] = 10000, 1
		} else {
			bigPaper[i], bigBag[i] = 1, 10000
		}
	}

	tests := []testCase{
		{"example 1: switch there and back", []int{4, 9, 8, 3}, []int{6, 2, 3, 7}, 3, 18},
		{"example 2: switching never pays off", []int{5, 5, 5}, []int{3, 4, 4}, 5, 15},
		{"example 3: switch pays off over time", []int{6, 6, 6}, []int{4, 4, 4}, 5, 17},
		{"edge: single gift, switch first", []int{10}, []int{1}, 6, 7},
		{"edge: free switching", []int{3, 8, 2, 9}, []int{5, 1, 7, 4}, 0, 10},
		{"edge: stay in bags through a slow gift", []int{9, 9, 3, 9, 9}, []int{1, 1, 5, 1, 1}, 4, 13},
		{"edge: 100000 gifts", bigPaper, bigBag, 10000, 500050000},
	}

	for _, tc := range tests {
		paper := append([]int(nil), tc.paper...)
		bag := append([]int(nil), tc.bag...)
		actual := minPackingTime(paper, bag, tc.switchTime)
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
