# Ski Lift District Split

**Difficulty:** Medium
**Topic:** Trees (Subtree Sums)

## Description

A ski resort has `n` lift stations numbered `0` to `n - 1`. They are joined
by `n - 1` two-way cable links, given as `edges`, where `edges[i] = [a, b]`
means stations `a` and `b` are linked directly. Every station can reach every
other station, so the stations and links form a **tree**. The links are
listed in no particular order, and either end of a link may come first.

Station `i` serves `loads[i]` skiers per hour.

For the coming season, management wants to split the resort into **two
maintenance districts** by shutting down **exactly one** cable link. Removing
a link from a tree breaks it into two connected groups of stations, and each
group becomes a district. The **load** of a district is the sum of
`loads[i]` over its stations.

The split is fairest when the two district loads are as close as possible.
Return the **smallest possible absolute difference** between the two district
loads, taken over every choice of link to shut down.

## Examples

### Example 1

**Input:** `loads = [5, 3, 8, 2, 6, 4]`,
`edges = [[0, 1], [0, 2], [1, 3], [1, 4], [2, 5]]`

**Output:** `4`

**Explanation:** The resort looks like this (load in parentheses):

```
          0(5)
         /    \
      1(3)    2(8)
     /   \       \
  3(2)   4(6)    5(4)
```

The total load is `28`. The five possible shutdowns give:

| Link shut down | District loads | Difference |
|----------------|----------------|------------|
| `0 - 1`        | `11` and `17`  | `6`        |
| `0 - 2`        | `12` and `16`  | `4`        |
| `1 - 3`        | `2` and `26`   | `24`       |
| `1 - 4`        | `6` and `22`   | `16`       |
| `2 - 5`        | `4` and `24`   | `20`       |

The best choice is the link `0 - 2`, with difference `4`.

### Example 2

**Input:** `loads = [7, 7]`, `edges = [[1, 0]]`

**Output:** `0`

**Explanation:** There is only one link. Shutting it down leaves two
districts with load `7` each.

### Example 3

**Input:** `loads = [1, 10, 1, 1]`, `edges = [[1, 0], [1, 2], [1, 3]]`

**Output:** `11`

**Explanation:** Station `1` is a hub linked to every other station. Any
shutdown cuts off a single outer station with load `1` and leaves the hub's
district with load `12`. The hub itself can never be split, so the best
possible difference is `12 - 1 = 11`.

## Constraints

- `2 <= n <= 10^5`, where `n == loads.length`
- `edges.length == n - 1`
- `edges[i].length == 2`
- `0 <= edges[i][0], edges[i][1] < n`, and `edges[i][0] != edges[i][1]`
- `edges` forms a single tree that connects all `n` stations.
- `0 <= loads[i] <= 10^4`
- The total load is at most `10^9`, so it fits in a 32-bit signed integer.
- The tree may be one long chain, so deep recursion can overflow the call
  stack in some languages.

## Follow-up

Management now wants **three** districts, made by shutting down exactly
**two** links. The goal is to minimize the difference between the heaviest
and the lightest district. Can you do better than trying every pair of links
in `O(n^2)`? (Hint: think about whether the two removed links lie on the same
root-to-leaf path or in separate branches.)
