# Gift Wrap Station

**Difficulty:** Easy
**Topic:** Dynamic Programming (two states)

## Description

A shop's gift counter has a line of `n` gifts that must be packed **in
order**, from gift `0` to gift `n - 1`. Each gift can be packed in one of
two ways:

- in **wrapping paper**, which takes `paper[i]` minutes, or
- in a **gift bag**, which takes `bag[i]` minutes.

The counter is small, so it can only be set up for one method at a time.
Changing the setup, from paper to bags or from bags to paper, takes
`switchTime` minutes. The setup can be changed before any gift, including
the first one.

At the start of the shift, the counter is set up for **paper**. It may be
left in either setup after the last gift.

Return the **minimum total number of minutes** needed to pack all the gifts,
counting both packing time and setup changes.

## Examples

### Example 1

**Input:** `paper = [4, 9, 8, 3]`, `bag = [6, 2, 3, 7]`, `switchTime = 3`

**Output:** `18`

**Explanation:**

| Step | Minutes | Running total |
|------|---------|---------------|
| Gift 0 in paper | 4 | 4 |
| Switch to bags | 3 | 7 |
| Gift 1 in a bag | 2 | 9 |
| Gift 2 in a bag | 3 | 12 |
| Switch to paper | 3 | 15 |
| Gift 3 in paper | 3 | 18 |

Staying with bags for gift 3 would take 7 minutes instead of 3 + 3, for a
total of 19.

### Example 2

**Input:** `paper = [5, 5, 5]`, `bag = [3, 4, 4]`, `switchTime = 5`

**Output:** `15`

**Explanation:** A bag is faster for every single gift, but the bags only
save 2 + 1 + 1 = 4 minutes in total. The switch costs 5, so it is best to
use paper throughout. Using bags throughout would take 5 + 3 + 4 + 4 = 16.

### Example 3

**Input:** `paper = [6, 6, 6]`, `bag = [4, 4, 4]`, `switchTime = 5`

**Output:** `17`

**Explanation:** Switch to bags before gift 0, then use bags throughout:
5 + 4 + 4 + 4 = 17. Paper throughout takes 18. No single gift saves enough
to pay for the switch, but the three gifts together do.

## Constraints

- `1 <= n == paper.length == bag.length <= 10^5`
- `1 <= paper[i], bag[i] <= 10^4`
- `0 <= switchTime <= 10^4`
- Aim for `O(n)` time and `O(1)` extra space.

## Follow-up

1. Return the actual plan as well: a string of `n` letters, `'P'` or `'B'`,
   giving the method used for each gift. If several plans are optimal, any
   of them is fine.
2. Suppose there are `k` packing methods instead of two, and changing
   between any two of them takes `switchTime`. Can you still solve it in
   `O(n * k)` time, rather than `O(n * k^2)`?
