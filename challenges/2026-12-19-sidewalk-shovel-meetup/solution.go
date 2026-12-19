package main

import "fmt"

// shovelSplit returns [anaCount, benCount]: how many segments each neighbor
// shovels when Ana works from the west end and Ben from the east end.
func shovelSplit(snow []int, anaSpeed int, benSpeed int) []int {
	// TODO: implement
	return []int{0, 0}
}

type testCase struct {
	name     string
	snow     []int
	anaSpeed int
	benSpeed int
	expected []int
}

func main() {
	big := make([]int, 100000)
	for i := range big {
		big[i] = 10000
	}
	tenOnesThenTen := []int{1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 10}

	tests := []testCase{
		{"example 1: equal speeds", []int{2, 4, 1, 3, 2}, 1, 1, []int{2, 3}},
		{"example 2: Ben twice as fast", []int{3, 3, 3, 3, 3, 3}, 1, 2, []int{2, 4}},
		{"example 3: last segment tie goes to Ana", []int{1, 2, 1}, 1, 1, []int{2, 1}},
		{"edge: single segment", []int{5}, 3, 7, []int{1, 0}},
		{"edge: tie in the middle, then more work", tenOnesThenTen, 1, 2, []int{7, 4}},
		{"edge: exact tie that floats get wrong", []int{1, 1, 1, 1, 3}, 10, 10, []int{4, 1}},
		{"edge: 100000 segments, needs 64-bit compare", big, 100, 99, []int{50251, 49749}},
	}

	for _, tc := range tests {
		input := append([]int(nil), tc.snow...)
		actual := shovelSplit(input, tc.anaSpeed, tc.benSpeed)
		ok := len(actual) == 2 && actual[0] == tc.expected[0] && actual[1] == tc.expected[1]
		status := "FAIL"
		if ok {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%v actual=%v\n", status, tc.name, tc.expected, actual)
	}
}
