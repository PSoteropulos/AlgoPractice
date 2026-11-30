# Odometer Reading Gap

**Difficulty:** Medium
**Topic:** Linked Lists

## Description

A fleet-tracking system stores every vehicle's odometer reading as a singly
linked list of decimal digits, **most significant digit first**. Readings can
be far longer than any built-in integer type, so they never get converted to
numbers.

Given the heads `a` and `b` of two such readings, return the head of a **new**
linked list (also most significant digit first) holding the absolute
difference `|a - b|`.

Rules for every list (inputs and output):

- Each node holds a single digit `0`–`9`.
- There are no leading zeros, except that the number zero is represented by
  a single node `0`.

You do not know in advance which reading is larger, and the two lists may have
different lengths. Your result must also follow the no-leading-zeros rule — be
careful when the top digits cancel out (e.g. `1000 - 999`).

You may build new nodes for the result. You may not convert either list into a
built-in integer or big-number type.

## Examples

### Example 1

**Input:** `a = 7 -> 2 -> 4 -> 3`, `b = 5 -> 6 -> 4`

**Output:** `6 -> 6 -> 7 -> 9`

**Explanation:** `7243 - 564 = 6679`.

### Example 2

**Input:** `a = 9 -> 9 -> 9`, `b = 1 -> 0 -> 0 -> 0`

**Output:** `1`

**Explanation:** `b` is larger here, so the answer is `1000 - 999 = 1`. The
digit-by-digit subtraction produces `0001`; the three leading zeros must be
dropped.

### Example 3

**Input:** `a = 4 -> 0 -> 2`, `b = 4 -> 0 -> 2`

**Output:** `0`

**Explanation:** The readings are equal, so the difference is zero, which is
represented by a single `0` node.

## Constraints

- The number of nodes in each list is in the range `[1, 10^4]`.
- `0 <= Node.val <= 9`
- Neither input has leading zeros (other than the single-node list `0`).

## Follow-up

Can you solve it in `O(n + m)` time **without modifying the input lists** and
without first reversing them? (Hint: once you know which reading is larger and
by how much the lengths differ, think about what a single "borrow" can and
cannot propagate through.)
