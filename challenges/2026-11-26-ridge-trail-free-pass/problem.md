# Ridge Trail Free Pass

**Difficulty:** Medium
**Topic:** Trees (Tree DP)

## Description

A mountain park's trail stations form a **rooted tree**. There are `n`
stations numbered `0` to `n - 1`; station `0` is the summit (the root), and for
every other station `i`, `parent[i]` is the station directly uphill from it
(`parent[0] == -1`). Note that a parent's index is **not** necessarily smaller
than its child's.

Visiting station `i` changes a hiker's energy by `values[i]`, which may be
positive (a snack hut) or negative (a steep climb).

A **hike** starts at any station and walks strictly **downhill**: from a
station it may move to one of that station's children, and it may stop at any
station. In other words, a hike is a sequence `s_1, s_2, ..., s_k` (`k >= 1`)
with `parent[s_{j+1}] == s_j` for every `j`. A hike may not turn back uphill.

You hold **one free pass** that you may use on **at most one** station of your
hike: that station's value counts as `0` instead of `values[i]`. The **score**
of a hike is the sum of the counted values of its stations.

Return the **maximum score** over all possible hikes.

Note: because a single-station hike can use the free pass on that station, the
answer is never negative.

## Examples

**Example 1**

```
Input:  parent = [-1,0,0,1,1,2,5], values = [3,-2,4,-10,5,-6,8]
Output: 15
```
Explanation: the tree is

```
            0(3)
          /      \
      1(-2)      2(4)
      /   \         \
  3(-10)  4(5)      5(-6)
                      \
                      6(8)
```

The hike `0 -> 2 -> 5 -> 6` scores `3 + 4 - 6 + 8 = 9` without the pass;
using the pass on station 5 raises it to `3 + 4 + 0 + 8 = 15`. No other hike
does better (for example, `0 -> 1 -> 4` with the pass on station 1 scores 8).

**Example 2**

```
Input:  parent = [-1,0,1], values = [-5,-1,-7]
Output: 0
```
Explanation: every station is negative. The best you can do is a one-station
hike with the free pass used on it, scoring `0`. (The hike `0 -> 1` with the
pass on station 0 scores `-1`.)

**Example 3**

```
Input:  parent = [-1,2,3,4,0], values = [6,9,-5,4,-5]
Output: 14
```
Explanation: the stations form a single chain `0 -> 4 -> 3 -> 2 -> 1` with
values `6, -5, 4, -5, 9`. The full chain scores `9` without the pass. There are
two negative stations but only one pass, so the best is to waive one of them:
`6 + 0 + 4 - 5 + 9 = 14` (or symmetrically `6 - 5 + 4 + 0 + 9 = 14`). Starting
lower, `3 -> 2 -> 1` with the pass scores only `4 + 0 + 9 = 13`.

## Constraints

- `1 <= n <= 100000`
- `parent.length == values.length == n`
- `parent[0] == -1`; for `i > 0`, `0 <= parent[i] < n`, and `parent` describes
  a valid tree rooted at station `0`
- `-10000 <= values[i] <= 10000`
- The answer fits in a 32-bit signed integer.
- The tree may be a single long chain, so deep recursion can overflow the call
  stack in some languages.

## Follow-up

Generalize to `k` free passes (`0 <= k <= n`). Can you still solve it in
`O(n * k)` time? What changes if a hike may also bend through a station (go up
one branch and down another), like a general path in the tree?
