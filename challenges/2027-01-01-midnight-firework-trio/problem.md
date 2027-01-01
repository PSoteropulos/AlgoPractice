# Midnight Firework Trio

**Difficulty:** Hard
**Topic:** Bit Manipulation (also: Dynamic Programming)

## Description

A city rings in the new year with fireworks launched from a barge. The barge
has `m` launch tubes, numbered `0` to `m - 1`. Each tube can be fired only once
during the night.

There are `n` firework shows on offer. Show `i` is described by two integers:

- `tubes[i]` is a bitmask of the tubes it fires. Bit `b` is set if the show
  uses tube `b`. Every show uses at least one tube.
- `cheers[i]` is how loudly the crowd will cheer for it.

The city wants to book a **trio**: exactly three different shows, chosen so
that **no two of them have a tube in common**. The trio is worth the sum of its
three `cheers` values. Tubes that none of the three shows use simply stay
unlit.

Return the **largest value** of any trio. If no trio can be booked, return
`-1`.

## Examples

### Example 1

**Input:** `m = 5`, `tubes = [7, 24, 1, 6, 8]`, `cheers = [10, 9, 4, 5, 6]`

**Output:** `18`

**Explanation:** In binary the masks are `00111`, `11000`, `00001`, `00110` and
`01000`. Only two trios are possible:

| Shows   | Masks                     | Value            |
|---------|---------------------------|------------------|
| 1, 2, 3 | `11000`, `00001`, `00110` | `9 + 4 + 5 = 18` |
| 2, 3, 4 | `00001`, `00110`, `01000` | `4 + 5 + 6 = 15` |

The two loudest shows, 0 and 1, have no tube in common, but together they use
all five tubes, so no third show can join them.

### Example 2

**Input:** `m = 4`, `tubes = [3, 5, 6, 8]`, `cheers = [10, 20, 30, 40]`

**Output:** `-1`

**Explanation:** The masks are `0011`, `0101`, `0110` and `1000`. Any two of
shows 0, 1 and 2 share a tube, so at most one of them can be booked. Together
with show 3 that makes only two shows.

### Example 3

**Input:** `m = 6`, `tubes = [1, 2, 2, 4, 56]`, `cheers = [5, 8, 8, 1, 3]`

**Output:** `16`

**Explanation:** Shows 1 and 2 are the loudest, but both need tube 1, so only
one of them can be booked. The best trio is that show with shows 0 and 4:
`8 + 5 + 3 = 16`. Tube 2 stays unlit.

## Constraints

- `1 <= m <= 14`
- `1 <= n == tubes.length == cheers.length <= 2 * 10^5`
- `1 <= tubes[i] < 2^m`
- `1 <= cheers[i] <= 10^9`
- The answer can exceed `2^31 - 1`, so use a 64-bit integer where your language
  needs one.
- Checking every trio, or even every pair, of shows is too slow. Aim for about
  `O(n + 3^m)` time.

## Follow-up

1. The city now wants exactly `k` shows instead of three, for a given
   `1 <= k <= m`. How does your approach extend, and what does it cost?
2. Suppose the city wants only **two** shows, but the barge has `m = 20` tubes.
   `3^20` is about 3.5 billion. How do you avoid that many steps?
