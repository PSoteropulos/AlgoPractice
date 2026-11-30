package main

import "fmt"

type ListNode struct {
	Val  int
	Next *ListNode
}

func buildList(values []int) *ListNode {
	dummy := &ListNode{}
	cur := dummy
	for _, v := range values {
		cur.Next = &ListNode{Val: v}
		cur = cur.Next
	}
	return dummy.Next
}

// limit guards against accidental cycles in the returned list.
func toList(head *ListNode, limit int) []int {
	result := []int{}
	for node := head; node != nil && len(result) < limit; node = node.Next {
		result = append(result, node.Val)
	}
	return result
}

func odometerGap(a *ListNode, b *ListNode) *ListNode {
	// TODO: implement
	return nil
}

func repeat(value, count int) []int {
	out := make([]int, count)
	for i := range out {
		out[i] = value
	}
	return out
}

func equalInts(a, b []int) bool {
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

type testCase struct {
	name     string
	a        []int
	b        []int
	expected []int
}

func main() {
	tests := []testCase{
		{"example 1", []int{7, 2, 4, 3}, []int{5, 6, 4}, []int{6, 6, 7, 9}},
		{"example 2: b larger, leading zeros dropped", []int{9, 9, 9}, []int{1, 0, 0, 0}, []int{1}},
		{"example 3: equal readings", []int{4, 0, 2}, []int{4, 0, 2}, []int{0}},
		{"edge: zero minus a number", []int{0}, []int{1, 2, 3}, []int{1, 2, 3}},
		{"edge: same length, b larger, top digits cancel", []int{5, 3, 1, 0}, []int{5, 3, 2, 0}, []int{1, 0}},
		{"edge: long borrow chain", append([]int{1}, repeat(0, 20)...), []int{1}, repeat(9, 20)},
	}

	for _, tc := range tests {
		result := odometerGap(buildList(tc.a), buildList(tc.b))
		actual := toList(result, len(tc.a)+len(tc.b)+2)
		status := "FAIL"
		if equalInts(actual, tc.expected) {
			status = "PASS"
		}
		fmt.Printf("[%s] %s: expected=%v actual=%v\n", status, tc.name, tc.expected, actual)
	}
}
