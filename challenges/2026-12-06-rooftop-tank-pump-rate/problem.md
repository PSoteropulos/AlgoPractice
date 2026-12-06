# Rooftop Tank Pump Rate

**Difficulty:** Medium
**Topic:** Binary Search (binary search on the answer, simulation)

## Description

An apartment building gets its water from a rooftop tank that holds at most
`capacity` liters. At the start of the day the tank holds `initial` liters.

The day is split into `n` hours. During hour `i` (from `0` to `n - 1`), two
things happen in this order:

1. **Refill.** A pump adds exactly `r` liters. If this would push the level
   above `capacity`, the tank fills to `capacity` and the extra water is
   spilled and lost. In other words, `level = min(capacity, level + r)`.
2. **Draw.** The residents use `demand[i]` liters. The tank must hold at
   least `demand[i]` liters at this moment. If it does, the level drops by
   `demand[i]`. If it doesn't, the tank **runs dry** and the rate `r` fails.

The pump runs at the same whole-number rate `r` (an integer `>= 0`) every hour.

Return the **smallest** rate `r` for which the tank never runs dry during the
day. If no rate works, return `-1`.

Note that the spill rule matters. Water pumped in during quiet hours can't be
saved past `capacity`, so a low rate can fail even when the total water
pumped over the day is more than the total demand.

## Examples

**Example 1**

```
Input:  capacity = 10, initial = 2, demand = [5, 3, 8, 2]
Output: 5
```
Explanation: Try `r = 4`. Hour 0: `2 + 4 = 6`, draw 5, leaving 1. Hour 1:
`1 + 4 = 5`, draw 3, leaving 2. Hour 2: `2 + 4 = 6`, which is less than
8, so the tank runs dry.
Try `r = 5`. Hour 0: `7 - 5 = 2`. Hour 1: `7 - 3 = 4`. Hour 2: `9 - 8 = 1`.
Hour 3: `6 - 2 = 4`. The tank never runs dry, so the answer is **5**.

**Example 2**

```
Input:  capacity = 8, initial = 0, demand = [0, 0, 0, 7, 7]
Output: 6
```
Explanation: With no capacity limit, `r = 3` would work (`15` liters pumped
for `14` used). But the tank holds only 8 liters. With `r = 3`, it is full
(8) after hour 2. Hour 3: still 8 after the spill, draw 7, leaving 1.
Hour 4: `1 + 3 = 4 < 7`, so it runs dry. In fact, after hour 3 the tank
holds at most `8 - 7 = 1` liter, so hour 4 needs `1 + r >= 7`, which means
`r >= 6`. With `r = 6`: the levels after each draw are `6, 8, 8, 1, 0`. The
answer is **6**.

**Example 3**

```
Input:  capacity = 5, initial = 5, demand = [1, 6]
Output: -1
```
Explanation: Hour 1 needs 6 liters at once, but the tank never holds more
than 5. No pump rate can help, so the answer is **-1**.

## Constraints

- `1 <= demand.length <= 10^5`
- `1 <= capacity <= 10^9`
- `0 <= initial <= capacity`
- `0 <= demand[i] <= 10^9`

The level plus one hour's refill can reach about `2 * 10^9`, so use 64-bit
arithmetic where your language's `int` is 32-bit.

## Follow-up

Why does a higher pump rate never make things worse, even with spilling?
Prove it, because that property is what makes binary search valid here.
Then, what is the smallest possible upper bound for the search range?
