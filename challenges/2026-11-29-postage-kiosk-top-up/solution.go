package main

import "fmt"

// minStampPurchases returns the fewest kiosk stamps to buy so every amount 1..target is payable, or -1.
func minStampPurchases(stamps []int, shop []int, target int) int {
	// TODO: implement
	return -1
}

func main() {
	type testCase struct {
		name     string
		stamps   []int
		shop     []int
		target   int
		expected int
	}
	tests := []testCase{
		{"example 1", []int{1, 3}, []int{2, 5}, 10, 2},
		{"example 2", []int{}, []int{1, 4}, 20, 8},
		{"example 3", []int{2, 6}, []int{3}, 5, -1},
		{"extra: drawer already enough", []int{1, 2, 4}, []int{7}, 7, 0},
		{"extra: drawer stamp too big", []int{5}, []int{1}, 1, 1},
		{"extra: large target", []int{}, []int{1, 3}, 1000000000, 333333335},
	}
	for _, tc := range tests {
		got := minStampPurchases(append([]int(nil), tc.stamps...), append([]int(nil), tc.shop...), tc.target)
		status := "FAIL"
		if got == tc.expected {
			status = "PASS"
		}
		fmt.Printf("%s %s: expected=%d got=%d\n", status, tc.name, tc.expected, got)
	}
}
