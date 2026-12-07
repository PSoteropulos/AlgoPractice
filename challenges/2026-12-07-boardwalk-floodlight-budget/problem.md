# Boardwalk Floodlight Budget

**Difficulty:** Hard
**Topic:** Dynamic Programming (prefix-cover DP, optimized with a heap or segment tree)

## Description

A seaside boardwalk has `n` food stalls in a row, numbered `0` to `n - 1`
from left to right. For the night market, **every** stall must be lit.

The city has a catalogue of floodlights you can rent. Floodlight `j` is
described by `lights[j] = [start, end, cost]`: if you rent it, it lights every
stall from `start` to `end` **inclusive**, and it costs `cost` coins. Each
floodlight in the catalogue can be rented at most once (if two entries look
identical, they are two separate floodlights).

You may rent any set of floodlights. Their ranges are allowed to overlap, and
it is fine for a stall to be lit by several floodlights.

Return the **minimum total cost** of a set of floodlights that lights every
stall `0, 1, ..., n - 1`. If no set of floodlights can light every stall,
return `-1`.

Note that the cheapest plan does not necessarily use the fewest floodlights,
and it may use overlapping floodlights even when non-overlapping ones exist.

## Examples

**Example 1**

```
Input:  n = 7,
        lights = [[0,3,5], [4,6,5], [0,1,2], [2,5,4], [6,6,1], [1,4,3]]
Output: 7
```
Explanation: Two floodlights are enough: `[0,3]` and `[4,6]` cost
`5 + 5 = 10`. But three floodlights are cheaper: `[0,1]` (2), `[2,5]` (4) and
`[6,6]` (1) light stalls `0-1`, `2-5` and `6`, for a total of **7**. No
cheaper set lights every stall.

**Example 2**

```
Input:  n = 5, lights = [[0,1,3], [3,4,2], [1,1,1]]
Output: -1
```
Explanation: No floodlight covers stall `2`, so the boardwalk can never be
fully lit.

**Example 3**

```
Input:  n = 4, lights = [[0,2,3], [1,3,3], [0,1,4], [2,3,4], [3,3,5]]
Output: 6
```
Explanation: The non-overlapping plans are `[0,1] + [2,3]` (8) and
`[0,2] + [3,3]` (8). The overlapping plan `[0,2] + [1,3]` lights stalls `1`
and `2` twice, but it costs only `3 + 3 = 6`, which is the minimum.

## Constraints

- `1 <= n <= 10^5`
- `1 <= lights.length <= 10^5`
- `lights[j].length == 3`
- `0 <= start <= end <= n - 1`
- `1 <= cost <= 10^9`

The answer can be as large as `10^5 * 10^9 = 10^14`, so return a 64-bit
integer where your language's `int` is 32-bit.

## Follow-up

A direct DP over prefixes is `O(n * m)` in the worst case. Can you get it to
`O((n + m) log m)`? As a bonus, find a second, completely different
formulation: model the stalls as nodes of a graph so that the answer is a
single shortest-path distance.
