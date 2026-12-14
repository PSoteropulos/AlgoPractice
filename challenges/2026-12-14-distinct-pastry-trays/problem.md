# Distinct Pastry Trays

**Difficulty:** Medium
**Topic:** Greedy (with Sorting)

## Description

A bakery's front window holds `n` display trays. Tray `i` currently holds
`counts[i]` pastries.

The window designer has one rule: **no two non-empty trays may hold the same
number of pastries.** Empty trays are fine, and any number of trays may be
empty.

Pastries can only be **taken off** trays. You cannot add pastries, and you
cannot move pastries from one tray to another.

Return the **minimum total number of pastries** that must be taken off so
that the window follows the rule.

## Examples

### Example 1

**Input:** `counts = [3, 3, 3]`

**Output:** `3`

**Explanation:** Leave one tray at `3`, take `1` pastry off the second tray
(leaving `2`), and take `2` off the third (leaving `1`). The trays now hold
`3, 2, 1`, which are all different. That is `0 + 1 + 2 = 3` pastries. No
cheaper option exists: three non-empty trays need three different values,
each at most `3`, so they must be exactly `3, 2, 1`. Emptying a tray instead
costs `3` for that tray alone and still leaves two trays at `3` to fix.

### Example 2

**Input:** `counts = [5, 2, 5, 7, 2]`

**Output:** `2`

**Explanation:** Lower one of the `5`s to `4` (1 pastry) and one of the `2`s
to `1` (1 pastry). The trays hold `4, 1, 5, 7, 2`, all different, for a total
of `2`.

### Example 3

**Input:** `counts = [4, 4, 1, 1]`

**Output:** `2`

**Explanation:** Lower one `4` to `3` (1 pastry). The two `1`s cannot both
stay non-empty, and a tray of `1` cannot be lowered to any other positive
value, so one of them is emptied (1 pastry). The trays hold `4, 3, 1, 0`. The
empty tray does not break the rule. Total: `1 + 1 = 2`.

## Constraints

- `1 <= counts.length <= 10^5`
- `1 <= counts[i] <= 10^9`
- The answer can exceed `2^31 - 1`, so return a 64-bit integer where the
  language distinguishes them.

## Follow-up

A simple approach keeps a set of used values and, for each tray, lowers it one
pastry at a time until it reaches a free value or `0`. Why is that too slow
for these constraints, and how does sorting the trays first let you decide
each tray's final value in `O(1)`?

Further: suppose each tray `i` also has a weight `w[i]`, and taking one
pastry off tray `i` costs `w[i]`. Does the same greedy still work? If not,
what does?
