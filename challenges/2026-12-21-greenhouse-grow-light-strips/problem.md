# Greenhouse Grow-Light Strips

**Difficulty:** Hard
**Topic:** Binary Search (binary search on the answer + greedy check)

## Description

A greenhouse bench holds `n` plant trays in a single row, numbered `0` to
`n - 1`. The array `light` gives the current light level of each tray:
`light[i]` is the light that tray `i` receives today.

You have `k` identical LED grow-light strips. Each strip is exactly `w`
trays long. When you mount a strip, you pick a starting tray `s` with
`0 <= s <= n - w`, and the strip adds `1` to the light level of every tray
from `s` to `s + w - 1` (inclusive). A strip must lie fully over the bench:
it cannot hang off either end.

Strips may overlap, and you may mount several strips at the same starting
tray. Their effects add up. You do not have to use all `k` strips.

The health of the bench depends on its **dimmest** tray. Return the
**largest possible value of the minimum light level** across all `n` trays
after you mount at most `k` strips.

## Examples

### Example 1

**Input:** `light = [2, 1, 4, 1, 3]`, `w = 2`, `k = 4`

**Output:** `3`

**Explanation:** Mount two strips at `s = 0` (covering trays 0–1) and two
strips at `s = 3` (covering trays 3–4). The light levels become
`[4, 3, 4, 3, 5]`, and the minimum is `3`.

A minimum of `4` is impossible: trays 1 and 3 would each need 3 more units,
and no strip of length 2 covers both of them, so that would take at least
`3 + 3 = 6` strips.

### Example 2

**Input:** `light = [5, 5, 0]`, `w = 2`, `k = 4`

**Output:** `4`

**Explanation:** The only legal strip positions are `s = 0` (trays 0–1) and
`s = 1` (trays 1–2). Tray 2 is lit only by strips at `s = 1`, so put all
four strips there: `[5, 9, 4]`, minimum `4`. Tray 2 can never get more than
`0 + 4 = 4`, so `4` is the best possible.

### Example 3

**Input:** `light = [3, 3, 3, 3]`, `w = 4`, `k = 2`

**Output:** `5`

**Explanation:** A strip covers the whole bench. Mounting both strips gives
`[5, 5, 5, 5]`.

## Constraints

- `1 <= n == light.length <= 10^5`
- `1 <= w <= n`
- `0 <= light[i] <= 10^9`
- `0 <= k <= 10^9`
- The answer can exceed `2^31 - 1`, so use a 64-bit integer type where
  your language needs one.
- Trying every target level one by one, or simulating strips one at a
  time, is far too slow. Aim for about `O(n log(k))`.

## Follow-up

1. Instead of maximizing the minimum for a fixed `k`, you are given a
   target level `T`. What is the **fewest** strips needed to bring every
   tray up to at least `T`?
2. Suppose each tray `i` can sit under at most `cap` *new* strips (heat
   limit). Does your greedy check still work? Why or why not?
