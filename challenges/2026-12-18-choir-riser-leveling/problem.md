# Choir Riser Leveling

**Difficulty:** Hard
**Topic:** Heaps (also: Sliding Window, Two Heaps)

## Description

A community choir stands in a single row of `n` adjustable risers, numbered
`0` to `n - 1` from left to right. Riser `i` is currently set to a height of
`heights[i]` centimeters.

For a photo shoot, the photographer will frame exactly `k` **consecutive**
risers at a time and slide the frame one riser to the right after each
shot, so there are `n - k + 1` shots in total. Shot `s` covers risers
`s, s + 1, ..., s + k - 1`.

Before each shot, the stage crew levels the framed risers: they pick a
single **integer** target height `v` and move every framed riser to exactly
`v`. Moving one riser from height `h` to height `v` costs `|h - v|`
(one unit per centimeter, raising or lowering). The crew always picks the
`v` that makes the total cost for that shot as small as possible.

Each shot is planned independently, starting from the **original**
heights. Adjustments made for one shot are undone before the next, so they
never carry over.

Return an array `answer` of length `n - k + 1`, where `answer[s]` is the
minimum total leveling cost for shot `s`.

## Examples

### Example 1

**Input:** `heights = [4, 1, 7, 3, 10]`, `k = 3`

**Output:** `[6, 6, 7]`

**Explanation:**

| Shot | Framed heights | Best `v` | Cost                              |
|------|----------------|----------|-----------------------------------|
| 0    | `[4, 1, 7]`    | 4        | `0 + 3 + 3 = 6`                   |
| 1    | `[1, 7, 3]`    | 3        | `2 + 4 + 0 = 6`                   |
| 2    | `[7, 3, 10]`   | 7        | `0 + 4 + 3 = 7`                   |

For shot 2, choosing `v = 8` instead would cost `1 + 5 + 2 = 8`, which is
worse.

### Example 2

**Input:** `heights = [5, 2, 2, 8]`, `k = 2`

**Output:** `[3, 0, 6]`

**Explanation:** With two risers, any `v` between the two heights
(inclusive) gives the same cost: their difference. Shot 0 costs
`|5 - 2| = 3`, shot 1 frames two risers that are already level, and shot 2
costs `|2 - 8| = 6`.

### Example 3

**Input:** `heights = [6, 2, 9, 2, 5, 11]`, `k = 4`

**Output:** `[11, 10, 13]`

**Explanation:**

- Shot 0 frames `[6, 2, 9, 2]`. Any `v` from 2 to 6 is optimal. For
  example, `v = 2` costs `4 + 0 + 7 + 0 = 11`.
- Shot 1 frames `[2, 9, 2, 5]`. With `v = 2` the cost is
  `0 + 7 + 0 + 3 = 10`.
- Shot 2 frames `[9, 2, 5, 11]`. With `v = 5` the cost is
  `4 + 3 + 0 + 6 = 13` (`v = 9` also gives 13).

## Constraints

- `1 <= k <= n == heights.length <= 10^5`
- `1 <= heights[i] <= 10^9`
- A single answer can be as large as about `5 * 10^13`, so it does **not**
  fit in a 32-bit integer. Use 64-bit integers (`long` / `int64`). In
  TypeScript, a plain `number` is exact for these values.
- An `O(n * k)` or `O(n * k log k)` solution is too slow for the largest
  inputs. Aim for `O(n log n)` (or `O(n log k)`).

## Follow-up

1. Suppose the cost of moving a riser were `(h - v)^2` instead of
   `|h - v|`, and `v` could be any real number. What would the best `v` be,
   and how much simpler does the sliding computation become?
2. Instead of a fixed window, the photographer sends a stream of
   operations: "add a riser of height `h`", "remove a riser of height `h`",
   and "what is the current leveling cost?". Does your structure still
   work, and what do you have to change?
