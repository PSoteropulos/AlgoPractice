package main

import "fmt"

// lazySusanSpin returns [r, happy]: the smallest spin that makes the most
// guests happy, and how many guests it makes happy.
func lazySusanSpin(want []int, reach []int) []int {
	// TODO: implement
	return []int{}
}

type testCase struct {
	name     string
	want     []int
	reach    []int
	expected []int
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

func main() {
	const n = 100000
	shiftedWant := make([]int, n)
	mixedReach := make([]int, n)
	fullReach := make([]int, n)
	for i := 0; i < n; i++ {
		shiftedWant[i] = (i + 40000) % n
		mixedReach[i] = i % 50000
		fullReach[i] = n
	}

	tests := []testCase{
		{"example 1: spins wrap past zero", []int{1, 2, 3, 0, 3, 4}, []int{0, 1, 0, 1, 0, 2}, []int{5, 4}},
		{"example 2: tie goes to the smaller spin", []int{0, 0, 2, 2}, []int{0, 0, 0, 0}, []int{0, 2}},
		{"example 3: some guests reach everything", []int{3, 3, 3, 4, 3}, []int{0, 2, 1, 0, 9}, []int{4, 4}},
		{"edge: single guest", []int{0}, []int{0}, []int{0, 1}},
		{"edge: reach meets itself across the table", []int{0, 3, 1, 3}, []int{2, 0, 0, 0}, []int{0, 2}},
		{"edge: 100000 guests, mixed reaches", shiftedWant, mixedReach, []int{60000, 100000}},
		{"edge: 100000 guests, reach covers the table", make([]int, n), fullReach, []int{0, 100000}},
	}

	for _, tc := range tests {
		actual := lazySusanSpin(append([]int(nil), tc.want...), append([]int(nil), tc.reach...))
		status := "FAIL"
		if equal(actual, tc.expected) {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%v actual=%v\n", status, tc.name, tc.expected, actual)
	}
}
