package main

import (
	"fmt"
	"reflect"
)

func beaconBlackout(n int, edges [][]int, sparks []int, damp []int) []int {
	// TODO: implement
	return []int{0, 0}
}

func main() {
	tests := []struct {
		name     string
		n        int
		edges    [][]int
		sparks   []int
		damp     []int
		expected []int
	}{
		{"example 1", 6, [][]int{{0, 1}, {1, 2}, {2, 3}, {3, 4}, {1, 5}}, []int{0}, []int{}, []int{4, 0}},
		{"example 2", 7, [][]int{{0, 1}, {1, 2}, {2, 3}, {3, 4}, {4, 5}, {5, 6}}, []int{0, 6}, []int{3}, []int{2, 1}},
		{"example 3", 5, [][]int{{0, 1}, {2, 3}}, []int{4}, []int{1}, []int{0, 4}},
		{"extra: single beacon", 1, [][]int{}, []int{0}, []int{}, []int{0, 0}},
		{"extra: damp beacon forces the long way round", 6,
			[][]int{{0, 1}, {1, 2}, {0, 3}, {3, 4}, {4, 5}, {5, 2}}, []int{0}, []int{1}, []int{4, 1}},
	}

	for _, tc := range tests {
		got := beaconBlackout(tc.n, tc.edges, tc.sparks, tc.damp)
		status := "FAIL"
		if reflect.DeepEqual(got, tc.expected) {
			status = "PASS"
		}
		fmt.Printf("%s %s: expected=%v got=%v\n", status, tc.name, tc.expected, got)
	}
}
