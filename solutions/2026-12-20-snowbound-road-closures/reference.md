# Snowbound Road Closures — Reference Solution

## Approach

**Run time backwards, and turn closures into additions.**

Union-find is good at *joining* groups but cannot *split* them. Closing a
road may split a cluster, so processing the closures forward does not fit.
Read in reverse, though, every closure becomes a road **opening**, and
openings only ever join clusters. That is exactly what union-find does well.

1. Mark every road that appears in `closures`.
2. Build a union-find (with sizes) from all roads that are **never** closed.
   This is the network after the very last closure. Track `best`, the
   largest cluster size, starting at `1` (every town is at least a cluster
   of one).
3. Walk `closures` from the last entry to the first. At step `k`:
   - The network right now is exactly the state after closures `0..k`, so
     record `answer[k] = best`.
   - Then reopen road `closures[k]`: union its two towns and update
     `best = max(best, size of the merged cluster)`. This gives the state
     after closures `0..k-1`, which is what step `k - 1` needs.

**Why `best` never has to go down.** Going backwards, clusters only merge,
so the largest cluster can only stay the same or grow. One running maximum
is enough. Going forwards it could shrink, and you would need much more
work to track it.

**Duplicate roads** need no special case. Opening a second road between two
towns that are already connected is a union inside one cluster, which
changes nothing.

## Code (Python)

```python
from typing import List


def largest_cluster_after_closures(n: int, roads: List[List[int]], closures: List[int]) -> List[int]:
    parent = list(range(n))
    size = [1] * n

    def find(x: int) -> int:
        # Iterative path halving: no recursion-depth problems on long chains.
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    def union(a: int, b: int) -> int:
        """Merge the clusters of a and b and return the merged cluster's size."""
        ra, rb = find(a), find(b)
        if ra == rb:
            return size[ra]
        if size[ra] < size[rb]:
            ra, rb = rb, ra
        parent[rb] = ra
        size[ra] += size[rb]
        return size[ra]

    closed = [False] * len(roads)
    for idx in closures:
        closed[idx] = True

    best = 1
    for i, (u, v) in enumerate(roads):
        if not closed[i]:
            best = max(best, union(u, v))

    answer = [0] * len(closures)
    for k in range(len(closures) - 1, -1, -1):
        answer[k] = best                  # state after closures[0..k]
        u, v = roads[closures[k]]
        best = max(best, union(u, v))     # reopen -> state after closures[0..k-1]
    return answer
```

## Complexity

- **Time:** `O(n + (roads.length) * α(n))`, where `α` is the inverse
  Ackermann function (effectively a small constant). Each road is unioned
  at most once.
- **Space:** `O(n + roads.length)` for the union-find arrays and the
  `closed` flags.

## Follow-up notes

1. *Number of clusters.* Start a counter at `n` and subtract one each time a
   union actually merges two different roots. Record the counter instead of
   `best`. Backwards, the count only goes down, and the same reverse sweep
   works.
2. *Mixed closures and reopenings.* With both kinds of event, the reversed
   timeline also contains splits, so plain union-find no longer applies.
   Standard tools are offline divide-and-conquer over time with a
   **rollback** union-find (union by size, no path compression, undo
   stack), or a fully dynamic connectivity structure.
