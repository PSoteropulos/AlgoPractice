package main

import "fmt"

func minDistrictGap(loads []int, edges [][]int) int {
	// TODO: implement
	return -1
}

type testCase struct {
	name     string
	loads    []int
	edges    [][]int
	expected int
}

func cloneEdges(edges [][]int) [][]int {
	out := make([][]int, len(edges))
	for i, e := range edges {
		out[i] = append([]int{}, e...)
	}
	return out
}

func main() {
	chainN := 99999
	chainLoads := make([]int, chainN)
	for i := range chainLoads {
		chainLoads[i] = 1
	}
	chainEdges := make([][]int, 0, chainN-1)
	for i := 0; i+1 < chainN; i++ {
		chainEdges = append(chainEdges, []int{i, i + 1})
	}

	tests := []testCase{
		{"example 1", []int{5, 3, 8, 2, 6, 4}, [][]int{{0, 1}, {0, 2}, {1, 3}, {1, 4}, {2, 5}}, 4},
		{"example 2", []int{7, 7}, [][]int{{1, 0}}, 0},
		{"example 3: unsplittable hub", []int{1, 10, 1, 1}, [][]int{{1, 0}, {1, 2}, {1, 3}}, 11},
		{"edge: all zero loads", []int{0, 0, 0}, [][]int{{0, 1}, {1, 2}}, 0},
		{"edge: heavy end, edges reversed and shuffled", []int{10, 1, 1, 1, 1}, [][]int{{4, 3}, {2, 3}, {1, 2}, {0, 1}}, 6},
		{"edge: long odd chain", chainLoads, chainEdges, 1},
	}

	for _, tc := range tests {
		actual := minDistrictGap(append([]int{}, tc.loads...), cloneEdges(tc.edges))
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
