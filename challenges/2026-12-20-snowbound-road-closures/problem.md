# Snowbound Road Closures

**Difficulty:** Medium
**Topic:** Union-Find (offline, processed in reverse)

## Description

A county has `n` towns, numbered `0` to `n - 1`, joined by two-way roads.
Road `i` is `roads[i] = [u, v]` and connects towns `u` and `v`. Two towns can
be joined by more than one road.

A blizzard is moving in. The road crew will close roads **one at a time**, in
the order given by `closures`. Each `closures[k]` is the index of a road in
`roads`. No road is closed twice, and a closed road never reopens. Some roads
may never be closed at all.

A **cluster** is a group of towns that can all reach each other using only
roads that are still open. A town with no open roads is a cluster of size `1`
by itself.

Return an array `answer` with the same length as `closures`. `answer[k]` is
the size of the **largest** cluster right after the first `k + 1` closures
(`closures[0]` through `closures[k]`).

## Examples

### Example 1

**Input:** `n = 5`, `roads = [[0,1],[1,2],[2,3],[3,4],[1,3]]`, `closures = [2,0,3]`

**Output:** `[5, 4, 3]`

**Explanation:**

| After closing | Open roads | Clusters | Largest |
|---------------|------------|----------|---------|
| road 2 (`2-3`) | `0-1`, `1-2`, `3-4`, `1-3` | `{0,1,2,3,4}` | 5 |
| road 0 (`0-1`) | `1-2`, `3-4`, `1-3` | `{0}`, `{1,2,3,4}` | 4 |
| road 3 (`3-4`) | `1-2`, `1-3` | `{0}`, `{1,2,3}`, `{4}` | 3 |

Closing road 2 does not split anything, because towns `2` and `3` are still
joined through town `1`.

### Example 2

**Input:** `n = 6`, `roads = [[0,1],[2,3],[3,4],[1,2],[0,1],[4,5]]`, `closures = [3,0,4,2]`

**Output:** `[4, 4, 4, 2]`

**Explanation:**

| After closing | Clusters | Largest |
|---------------|----------|---------|
| road 3 (`1-2`) | `{0,1}`, `{2,3,4,5}` | 4 |
| road 0 (`0-1`) | `{0,1}` (still joined by road 4), `{2,3,4,5}` | 4 |
| road 4 (`0-1`) | `{0}`, `{1}`, `{2,3,4,5}` | 4 |
| road 2 (`3-4`) | `{0}`, `{1}`, `{2,3}`, `{4,5}` | 2 |

Roads 0 and 4 both join towns `0` and `1`. Closing one of them leaves the
two towns connected.

### Example 3

**Input:** `n = 4`, `roads = [[0,1],[2,3]]`, `closures = [1,0]`

**Output:** `[2, 1]`

**Explanation:** After road 1 closes, `{0,1}` is the largest cluster. After
road 0 closes, every town stands alone, so the largest cluster has size `1`.

## Constraints

- `1 <= n <= 10^5`
- `0 <= roads.length <= 2 * 10^5`
- `roads[i].length == 2`
- `0 <= u, v < n` and `u != v`
- `0 <= closures.length <= roads.length`
- `0 <= closures[k] < roads.length`, and all values in `closures` are distinct
- Recomputing the clusters after every closure is `O(closures.length * (n + roads.length))`,
  which is too slow. Aim for roughly `O((n + roads.length) * α(n))`.

## Follow-up

1. Instead of the largest cluster, return the **number** of clusters after
   each closure. What changes?
2. Suppose closures and reopenings are mixed together and you must answer
   after every event. Why does the reverse trick stop working, and what
   would you need instead?
