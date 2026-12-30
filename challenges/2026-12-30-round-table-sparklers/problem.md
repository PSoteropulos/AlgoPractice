# Round Table Sparklers

**Difficulty:** Medium
**Topic:** Greedy (also: Arrays)

## Description

`n` guests sit around a **circular** table at a New Year's Eve party. Guest
`i` has a cheer score of `cheer[i]`. Guest `i` sits next to guest `i + 1`, and
because the table is round, guest `n - 1` also sits next to guest `0`. Every
guest therefore has exactly two neighbors.

The host hands out sparklers under two rules:

1. Every guest gets **at least one** sparkler.
2. If two neighbors have **different** cheer scores, the one with the higher
   score gets **strictly more** sparklers than the other.

Neighbors with **equal** cheer scores do not constrain each other: they may
receive the same number of sparklers or different numbers.

Return the **minimum total number of sparklers** the host needs.

## Examples

### Example 1

**Input:** `cheer = [2, 4, 3, 1]`

**Output:** `8`

**Explanation:** Hand out `[2, 3, 2, 1]`. Guest `0` (score `2`) sits next to
guest `3` (score `1`) across the wrap-around, so guest `0` needs at least `2`
sparklers. Guest `2` (score `3`) also sits next to guest `3` and needs at
least `2`. Guest `1` must beat both of those, so needs at least `3`. The total
is `2 + 3 + 2 + 1 = 8`. If the guests sat in a straight row instead, `7` would
be enough.

### Example 2

**Input:** `cheer = [5, 5, 5, 5]`

**Output:** `4`

**Explanation:** All neighbors have equal scores, so only rule 1 applies and
everyone gets one sparkler.

### Example 3

**Input:** `cheer = [1, 3, 3, 2, 2, 4]`

**Output:** `9`

**Explanation:** Hand out `[1, 2, 2, 1, 1, 2]`. Guests `1` and `2` tie with
each other, but each also has a neighbor with a lower score, so each needs
`2`. Guests `3` and `4` tie, and neither has a neighbor with a lower score, so
`1` is enough for each. Guest `5` has lower-scoring neighbors on both sides
(guests `4` and `0`), each holding `1`, so needs `2`.

## Constraints

- `3 <= cheer.length <= 10^5`
- `0 <= cheer[i] <= 10^9`
- The answer can exceed `2^31 - 1`, so return a 64-bit integer where the
  language distinguishes them.

## Follow-up

If the table were a straight row, one left-to-right pass and one
right-to-left pass would settle it. On a circle there is no obvious place to
start. Is there a guest whose sparkler count you can know for certain before
looking at anyone else, and how does that help?

Further: can you solve it with only `O(1)` extra space?
