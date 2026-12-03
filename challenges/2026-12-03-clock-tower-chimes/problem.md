# Clock Tower Chimes

**Difficulty:** Hard
**Topic:** Math / Number Theory (inclusion-exclusion, LCM, binary search on the answer)

## Description

An old clock tower holds several bells. Bell `i` has a **period** of
`periods[i]` seconds: it rings at every positive multiple of its period,
that is at seconds `periods[i]`, `2 * periods[i]`, `3 * periods[i]`, and so
on. The clock starts at second `0`, when no bell rings.

A second is a **chime moment** if **at least one** bell rings during it.
When several bells ring in the same second, that second still counts as
**one** chime moment.

Given the array `periods` and a positive integer `k`, return the second
(a positive integer) at which the `k`-th chime moment happens.

Notes:

- Two bells may have the same period, and one period may be a multiple of
  another. Neither case creates extra chime moments.
- The answer can be as large as `10^18`, so it needs a 64-bit integer type
  (or `bigint` in TypeScript). The least common multiple of several periods
  can be far bigger than that, so be careful about overflow when you
  combine them.

## Examples

### Example 1

**Input:** `periods = [4, 6]`, `k = 5`

**Output:** `16`

**Explanation:** Bell 0 rings at `4, 8, 12, 16, 20, 24, ...` and bell 1
rings at `6, 12, 18, 24, ...`. Merged without repeats, the chime moments
are `4, 6, 8, 12, 16, 18, 20, 24, ...`. Second `12` is shared by both bells
and counts once. The 5th chime moment is second `16`.

### Example 2

**Input:** `periods = [3, 5, 7]`, `k = 10`

**Output:** `18`

**Explanation:** The chime moments in order are
`3, 5, 6, 7, 9, 10, 12, 14, 15, 18, ...`. The 10th is second `18`. Second
`15` is a multiple of both 3 and 5 and still counts as one moment.

### Example 3

**Input:** `periods = [6, 2, 4, 2]`, `k = 4`

**Output:** `8`

**Explanation:** Every multiple of 6 or 4 is also a multiple of 2, and the
duplicate period 2 adds nothing new. The chime moments are exactly the even
seconds `2, 4, 6, 8, ...`, so the 4th is second `8`.

## Constraints

- `1 <= periods.length <= 12`
- `1 <= periods[i] <= 10^9`
- `1 <= k <= 10^9`
- The answer always fits in a signed 64-bit integer (it is at most
  `min(periods) * k <= 10^18`).

## Follow-up

Counting chime moments one second at a time could take up to `10^18`
steps. Can you write a function that counts the chime moments in
`[1, x]` in `O(2^m)` time, where `m = periods.length`, using
inclusion-exclusion over subsets of bells and the LCM of each subset?
Then use it to find the answer in about `O(2^m * log(min(periods) * k))`
total time. The LCM of a subset can exceed 64 bits, so how do you detect
that safely and skip the subset?
