package main

import "fmt"

// criticalTasks returns the indices of all critical tasks in increasing
// order, or an empty slice if the dependencies contain a cycle.
func criticalTasks(durations []int, deps [][]int) []int {
	// TODO: implement
	return []int{}
}

type testCase struct {
	name      string
	durations []int
	deps      [][]int
	expected  []int
}

func equal(a, b []int) bool {
	if len(a) != len(b) {
		return false
	}
	for i := range a {
		if a[i] != b[i] {
			return false
		}
	}
	return true
}

func show(xs []int) string {
	if len(xs) <= 10 {
		return fmt.Sprint(xs)
	}
	return fmt.Sprintf("<%d items>", len(xs))
}

func main() {
	const chainN = 100000
	chainDurations := make([]int, chainN)
	chainDeps := make([][]int, 0, chainN-2) // task 99999 stands alone
	chainExpected := make([]int, 0, chainN-1)
	for i := 0; i < chainN; i++ {
		chainDurations[i] = 1
		if i < chainN-2 {
			chainDeps = append(chainDeps, []int{i, i + 1})
		}
		if i < chainN-1 {
			chainExpected = append(chainExpected, i)
		}
	}

	tests := []testCase{
		{"example 1: one task has slack", []int{3, 2, 4, 1, 2},
			[][]int{{0, 1}, {0, 2}, {1, 3}, {2, 3}, {3, 4}}, []int{0, 2, 3, 4}},
		{"example 2: cycle means no build", []int{1, 1, 1},
			[][]int{{0, 1}, {1, 2}, {2, 0}}, []int{}},
		{"example 3: two separate critical tasks", []int{5, 2, 5, 1},
			[][]int{{1, 3}}, []int{0, 2}},
		{"edge: single task", []int{7}, [][]int{}, []int{0}},
		{"edge: tied paths are both critical", []int{1, 2, 2, 1},
			[][]int{{0, 1}, {0, 2}, {1, 3}, {2, 3}}, []int{0, 1, 2, 3}},
		{"edge: duplicate dependency", []int{2, 3},
			[][]int{{0, 1}, {0, 1}}, []int{0, 1}},
		{"edge: cycle in one part only", []int{1, 1, 1, 1},
			[][]int{{0, 1}, {2, 3}, {3, 2}}, []int{}},
		{"edge: 99999-task chain plus a loner", chainDurations, chainDeps, chainExpected},
	}

	for _, tc := range tests {
		actual := criticalTasks(tc.durations, tc.deps)
		status := "FAIL"
		if equal(actual, tc.expected) {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%s actual=%s\n", status, tc.name, show(tc.expected), show(actual))
	}
}
