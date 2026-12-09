package main

import "fmt"

func totalSwing(readings []int) int64 {
	// TODO: implement
	return 0
}

type testCase struct {
	name     string
	readings []int
	expected int64
}

func main() {
	const n = 100000
	sawtooth := make([]int, n)
	ramps := make([]int, n)
	for i := 0; i < n; i++ {
		if i%2 == 1 {
			sawtooth[i] = 10000
		}
		ramps[i] = i % 10001
	}

	tests := []testCase{
		{"example 1", []int{3, 1, 4}, 8},
		{"example 2: repeated readings", []int{9, 7, 7, 3}, 18},
		{"example 3: all equal", []int{5, 5, 5}, 0},
		{"extra: single reading", []int{42}, 0},
		{"extra: strictly increasing", []int{1, 2, 3, 4, 5}, 20},
		{"extra: alternating with ties", []int{6, 1, 6, 1, 6}, 50},
		{"extra: 100000 readings, 0/10000 sawtooth", sawtooth, 49999500000000},
		{"extra: 100000 readings, repeating ramps", ramps, 46666666649880},
	}

	for _, tc := range tests {
		actual := totalSwing(append([]int{}, tc.readings...))
		status := "FAIL"
		if actual == tc.expected {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d\n", status, tc.name, tc.expected, actual)
	}
}
