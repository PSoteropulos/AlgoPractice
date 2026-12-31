package main

import "fmt"

type ListNode struct {
	Val  int
	Next *ListNode
}

func loopDuration(head *ListNode) int {
	// TODO: implement
	return -1
}

func build(values []int, loopTo int) []*ListNode {
	nodes := make([]*ListNode, len(values))
	for i, v := range values {
		nodes[i] = &ListNode{Val: v}
	}
	for i := 0; i+1 < len(nodes); i++ {
		nodes[i].Next = nodes[i+1]
	}
	if loopTo >= 0 {
		nodes[len(nodes)-1].Next = nodes[loopTo]
	}
	return nodes
}

func isUnchanged(nodes []*ListNode, values []int, loopTo int) bool {
	for i, node := range nodes {
		var want *ListNode
		if i+1 < len(nodes) {
			want = nodes[i+1]
		} else if loopTo >= 0 {
			want = nodes[loopTo]
		}
		if node.Val != values[i] || node.Next != want {
			return false
		}
	}
	return true
}

type testCase struct {
	name     string
	values   []int
	loopTo   int
	expected int
}

func main() {
	big := make([]int, 100000)
	for i := range big {
		big[i] = 10000
	}

	tests := []testCase{
		{"example 1: opening clip is outside the loop", []int{5, 3, 8, 2}, 1, 13},
		{"example 2: no loop", []int{4, 6, 1}, -1, 0},
		{"example 3: equal lengths, different clips", []int{7, 7, 7, 7, 7}, 3, 14},
		{"edge: empty reel", []int{}, -1, 0},
		{"edge: single clip, no loop", []int{9}, -1, 0},
		{"edge: single clip repeats itself", []int{9}, 0, 9},
		{"edge: whole reel loops", []int{1, 2, 3, 4}, 0, 10},
		{"edge: only the last clip repeats", []int{1, 2, 3, 4}, 3, 4},
		{"edge: 100000 clips, all in the loop", big, 0, 1000000000},
		{"edge: 100000 clips, short loop at the end", big, 99997, 30000},
	}

	for _, tc := range tests {
		nodes := build(tc.values, tc.loopTo)
		var head *ListNode
		if len(nodes) > 0 {
			head = nodes[0]
		}
		actual := loopDuration(head)
		unchanged := isUnchanged(nodes, tc.values, tc.loopTo)
		status := "FAIL"
		if actual == tc.expected && unchanged {
			status = "PASS"
		}
		note := ""
		if !unchanged {
			note = " (list was modified)"
		}
		fmt.Printf("[%s] %s: expected=%d actual=%d%s\n", status, tc.name, tc.expected, actual, note)
	}
}
