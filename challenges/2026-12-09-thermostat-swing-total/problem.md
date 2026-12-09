# Thermostat Swing Total

**Difficulty:** Medium
**Topic:** Stacks / Queues (monotonic stack, contribution counting)

## Description

A smart thermostat logs one temperature reading per minute. The log is the
integer array `readings`, where `readings[i]` is the reading taken at minute
`i`.

For any **window** of the log (a non-empty contiguous block
`readings[l..r]` with `l <= r`), its **swing** is the highest reading in the
window minus the lowest reading in the window. A window with only one reading
has a swing of `0`.

Return the **sum of the swings of every window** of the log. A log of length
`n` has exactly `n * (n + 1) / 2` windows. Windows that hold the same values
but start at different minutes are counted separately.

## Examples

**Example 1**

```
Input:  readings = [3, 1, 4]
Output: 8
```
Explanation: The six windows are:

| Window      | Max | Min | Swing |
|-------------|-----|-----|-------|
| `[3]`       | 3   | 3   | 0     |
| `[1]`       | 1   | 1   | 0     |
| `[4]`       | 4   | 4   | 0     |
| `[3, 1]`    | 3   | 1   | 2     |
| `[1, 4]`    | 4   | 1   | 3     |
| `[3, 1, 4]` | 4   | 1   | 3     |

The total is `0 + 0 + 0 + 2 + 3 + 3 = 8`.

**Example 2**

```
Input:  readings = [9, 7, 7, 3]
Output: 18
```
Explanation: The single-reading windows add `0`. The windows of length 2 are
`[9, 7]` (swing 2), `[7, 7]` (swing 0) and `[7, 3]` (swing 4), which add `6`.
The windows of length 3 are `[9, 7, 7]` (swing 2) and `[7, 7, 3]` (swing 4),
which add `6`. The whole log `[9, 7, 7, 3]` has swing `9 - 3 = 6`. The total
is `0 + 6 + 6 + 6 = 18`. Note the repeated `7`: a window's maximum or minimum
may appear more than once, but the window's swing is still counted only once.

**Example 3**

```
Input:  readings = [5, 5, 5]
Output: 0
```
Explanation: Every window holds only the value `5`, so every swing is `0`.

## Constraints

- `1 <= readings.length <= 10^5`
- `0 <= readings[i] <= 10^4`
- The answer is at most about `5 * 10^13`, so it fits in a 64-bit integer
  (and is exactly representable as a JavaScript/TypeScript `number`). Use a
  64-bit integer type (`long` / `int64`) for the result in C#, Java and Go.

## Follow-up

The obvious approach looks at all `O(n^2)` windows, which is too slow for
`n = 10^5`. Can you do it in `O(n)` time? Hint: instead of asking "what is the
swing of each window?", ask "in how many windows is `readings[i]` the maximum,
and in how many is it the minimum?" Be careful with equal readings: each
window must credit its maximum (and its minimum) to exactly **one** index.
