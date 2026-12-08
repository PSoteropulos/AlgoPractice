# Farmers Market Shopping Stretch

**Difficulty:** Medium
**Topic:** Two Pointers / Sliding Window (variable-size window with per-type counters)

## Description

A farmers market is set up along a straight country road. There are `n`
stalls. Stall `i` stands at mile marker `positions[i]` and sells one kind of
produce, `types[i]`. The stalls are listed in order along the road, so
`positions` is sorted in **non-decreasing** order. Several stalls may share
the same mile marker.

There are `k` kinds of produce, numbered `0` to `k - 1`. Your shopping list
is the array `need` of length `k`: you must buy from **at least** `need[t]`
different stalls that sell kind `t`. If `need[t] = 0`, you do not need kind
`t` at all. Each stall counts once, no matter how much you buy there.

You will be dropped off somewhere on the road, walk in one direction, and be
picked up somewhere else. In other words, you choose a stretch of road
`[L, R]` with `L <= R`, and you can shop at every stall whose position is in
that stretch (inclusive). Walking the stretch costs `R - L` miles.

Return the **minimum number of miles** you must walk to fill your whole
shopping list. If no stretch of road satisfies the list, return `-1`. If the
list asks for nothing at all, the answer is `0`.

## Examples

**Example 1**

```
Input:  positions = [1, 3, 4, 8, 10, 11]
        types     = [0, 1, 0, 2, 1, 2]
        need      = [1, 1, 1]
Output: 5
```
Explanation: You need one stall of each kind. Walking from mile 3 to mile 8
passes stalls of kinds `1` (mile 3), `0` (mile 4) and `2` (mile 8), which is
5 miles. The stretch `[8, 11]` is shorter but has no kind `0` stall, and
`[4, 10]` works but is 6 miles. No stretch shorter than 5 miles has all three
kinds, so the answer is **5**.

**Example 2**

```
Input:  positions = [0, 2, 2, 5, 6, 9, 12]
        types     = [1, 0, 1, 1, 0, 0, 1]
        need      = [2, 2]
Output: 4
```
Explanation: You need two kind-`0` stalls (at miles 2, 6, 9) and two
kind-`1` stalls (at miles 0, 2, 5, 12). The stretch `[2, 6]` contains both
stalls at mile 2 (one of each kind), the kind-`1` stall at mile 5 and the
kind-`0` stall at mile 6. That makes two of each kind in 4 miles. Any
stretch with two kind-`0` stalls must reach from mile 2 to 6, from 6 to 9,
or wider. `[6, 9]` contains no kind-`1` stall at all, so the answer is **4**.

**Example 3**

```
Input:  positions = [5, 7, 9]
        types     = [0, 0, 1]
        need      = [1, 2]
Output: -1
```
Explanation: The list asks for two kind-`1` stalls, but the whole market has
only one. No stretch can satisfy it, so the answer is **-1**.

## Constraints

- `1 <= n == positions.length == types.length <= 10^5`
- `0 <= positions[i] <= 10^9`
- `positions[i] <= positions[i + 1]` for all valid `i`
- `1 <= k == need.length <= 10^5`
- `0 <= types[i] < k`
- `0 <= need[t] <= n`

## Follow-up

Your solution should run in `O(n + k)` time. Why is it enough to consider
only stretches that start and end exactly at a stall's position? And what
breaks in your approach if the stalls were **not** given in sorted order, or
if the road were a closed loop (so a stretch could wrap around)?
