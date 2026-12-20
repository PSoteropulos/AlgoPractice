package main

import "fmt"

// largestClusterAfterClosures returns answer where answer[k] is the size of
// the largest cluster of towns right after the first k + 1 road closures.
func largestClusterAfterClosures(n int, roads [][]int, closures []int) []int {
	// TODO: implement
	return []int{}
}

type testCase struct {
	name     string
	n        int
	roads    [][]int
	closures []int
	expected []int
}

func show(values []int) string {
	if len(values) > 20 {
		return fmt.Sprintf("length=%d", len(values))
	}
	return fmt.Sprint(values)
}

func main() {
	const bigN = 100000
	pathRoads := make([][]int, bigN-1)
	pathClosures := make([]int, bigN-1)
	pathExpected := make([]int, bigN-1)
	for i := 0; i < bigN-1; i++ {
		pathRoads[i] = []int{i, i + 1}
		pathClosures[i] = i
		pathExpected[i] = bigN - 1 - i
	}

	tests := []testCase{
		{"example 1: closing a cycle road splits nothing", 5,
			[][]int{{0, 1}, {1, 2}, {2, 3}, {3, 4}, {1, 3}}, []int{2, 0, 3}, []int{5, 4, 3}},
		{"example 2: duplicate roads", 6,
			[][]int{{0, 1}, {2, 3}, {3, 4}, {1, 2}, {0, 1}, {4, 5}}, []int{3, 0, 4, 2}, []int{4, 4, 4, 2}},
		{"example 3: everything closes", 4, [][]int{{0, 1}, {2, 3}}, []int{1, 0}, []int{2, 1}},
		{"edge: single town, no roads", 1, [][]int{}, []int{}, []int{}},
		{"edge: no closures", 3, [][]int{{0, 1}, {1, 2}}, []int{}, []int{}},
		{"edge: 100000-town chain closed west to east", bigN, pathRoads, pathClosures, pathExpected},
	}

	for _, tc := range tests {
		roadsCopy := make([][]int, len(tc.roads))
		for i, r := range tc.roads {
			roadsCopy[i] = append([]int(nil), r...)
		}
		actual := largestClusterAfterClosures(tc.n, roadsCopy, append([]int(nil), tc.closures...))
		ok := len(actual) == len(tc.expected)
		for i := 0; ok && i < len(actual); i++ {
			ok = actual[i] == tc.expected[i]
		}
		status := "FAIL"
		if ok {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%s actual=%s\n", status, tc.name, show(tc.expected), show(actual))
	}
}
