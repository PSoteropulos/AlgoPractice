# Ascending Photo Lineup

**Difficulty:** Easy
**Topic:** Linked Lists

## Description

A class is lined up single file for a yearbook photo. The line is a singly
linked list: `head` is the person at the front, and each node's `val` is that
person's height in centimeters.

The photographer wants heights that never go down from front to back. They
walk the line once, from front to back, and apply this rule:

- The person at the front always stays.
- Every later person stays **only if** their height is **greater than or
  equal to** the height of the **most recent person who stayed**. Otherwise
  they step out of the line.

Note that each person is compared with the last person who *stayed*, not
with the person who was originally in front of them.

Return the `head` of the line after the walk. The people who stay keep their
original relative order. Build the result by relinking the existing nodes; do
not create new nodes. An empty line stays empty.

## Examples

### Example 1

**Input:** `head = [150, 160, 155, 170, 165, 170]`

**Output:** `[150, 160, 170, 170]`

**Explanation:**

| Person | Last who stayed | Result |
|--------|-----------------|--------|
| 150    | (front)         | stays  |
| 160    | 150             | stays  |
| 155    | 160             | out    |
| 170    | 160             | stays  |
| 165    | 170             | out    |
| 170    | 170             | stays (a tie is allowed) |

### Example 2

**Input:** `head = [180, 170, 160]`

**Output:** `[180]`

**Explanation:** Each person behind the front is shorter than `180`, so only
the front person stays.

### Example 3

**Input:** `head = [5, 1, 2, 3, 4, 6]`

**Output:** `[5, 6]`

**Explanation:** `1` is shorter than `5`, so it steps out. `2`, `3` and `4`
are each taller than the person originally in front of them, but they are
compared with `5`, the last person who stayed, so they step out too. `6` is
at least `5`, so it stays.

## Constraints

- The number of nodes is in the range `[0, 10^5]`.
- `1 <= Node.val <= 10^5`
- Use `O(1)` extra space beyond the input list.

## Follow-up

1. Change the rule: a person stays only if **nobody behind them** is strictly
   taller. (The last person always stays.) The result is then non-increasing
   from front to back. Can you still solve it in one or two passes with
   `O(1)` extra space? Hint: what happens if you reverse the list first?
2. The people who stepped out should form a second line, in the order they
   left. Return both heads in one pass without creating new nodes.
