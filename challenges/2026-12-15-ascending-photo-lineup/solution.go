package main

import "fmt"

type ListNode struct {
	Val  int
	Next *ListNode
}

func ascendingLineup(head *ListNode) *ListNode {
	// TODO: implement
	return head
}

func build(values []int) (*ListNode, []*ListNode) {
	nodes := make([]*ListNode, len(values))
	for i, v := range values {
		nodes[i] = &ListNode{Val: v}
	}
	for i := 0; i+1 < len(nodes); i++ {
		nodes[i].Next = nodes[i+1]
	}
	if len(nodes) == 0 {
		return nil, nodes
	}
	return nodes[0], nodes
}

func collect(head *ListNode, limit int) []*ListNode {
	out := []*ListNode{}
	for head != nil && len(out) <= limit {
		out = append(out, head)
		head = head.Next
	}
	return out
}

func show(values []int) string {
	if len(values) <= 12 {
		return fmt.Sprint(values)
	}
	return fmt.Sprintf("<%d values>", len(values))
}

type testCase struct {
	name     string
	values   []int
	expected []int
}

func main() {
	longRising := make([]int, 100000)
	for i := range longRising {
		longRising[i] = i + 1
	}

	tests := []testCase{
		{"example 1: dips are removed, ties stay", []int{150, 160, 155, 170, 165, 170}, []int{150, 160, 170, 170}},
		{"example 2: strictly decreasing line", []int{180, 170, 160}, []int{180}},
		{"example 3: compare with last who stayed", []int{5, 1, 2, 3, 4, 6}, []int{5, 6}},
		{"edge: empty line", []int{}, []int{}},
		{"edge: single person", []int{7}, []int{7}},
		{"edge: all equal heights", []int{4, 4, 4, 4}, []int{4, 4, 4, 4}},
		{"edge: tall last person after many dips", []int{9, 3, 8, 2, 7, 1, 9, 10, 9}, []int{9, 9, 10}},
		{"edge: 100000 already rising", longRising, longRising},
	}

	for _, tc := range tests {
		head, originals := build(tc.values)
		originalSet := make(map[*ListNode]bool, len(originals))
		for _, n := range originals {
			originalSet[n] = true
		}
		resultNodes := collect(ascendingLineup(head), len(tc.values))
		actual := make([]int, len(resultNodes))
		reused := true
		for i, n := range resultNodes {
			actual[i] = n.Val
			if !originalSet[n] {
				reused = false
			}
		}
		ok := reused && len(actual) == len(tc.expected)
		for i := 0; ok && i < len(actual); i++ {
			if actual[i] != tc.expected[i] {
				ok = false
			}
		}
		status := "FAIL"
		if ok {
			status = "PASS"
		}
		note := ""
		if !reused {
			note = " (new nodes created)"
		}
		fmt.Printf("[%s] %s: expected=%s actual=%s%s\n", status, tc.name, show(tc.expected), show(actual), note)
	}
}
