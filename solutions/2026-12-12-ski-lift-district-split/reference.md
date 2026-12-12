# Ski Lift District Split — Reference Solution

## Approach

Root the tree at station `0`. Every link joins some station `u` to its parent.
Shutting that link down cuts off exactly the **subtree of `u`**, so the two
district loads are:

- `sub[u]`, the total load in `u`'s subtree, and
- `total - sub[u]`, everything else.

The difference is `|total - 2 * sub[u]|`. So the job is to compute every
subtree sum once and take the minimum of that expression over all non-root
stations (each non-root station stands for exactly one link).

Steps:

1. Build an adjacency list from `edges`. The links are undirected and come in
   any order, so add each one in both directions.
2. Walk the tree from station `0` with an **explicit stack** (no recursion),
   recording each station's parent and the order stations are visited. In
   that order every parent comes before its children.
3. Go through the visit order **backwards**. By the time a station is
   reached, all of its descendants have already been added into it, so add
   its finished `sub[u]` into `sub[parent[u]]`.
4. `total = sub[0]`. The answer is `min(|total - 2 * sub[u]|)` over
   `u = 1 .. n - 1`.

Using an explicit stack matters: the tree can be a chain of `10^5` stations,
which would overflow the default recursion limit in Python and can overflow
the call stack in other languages.

A common mistake is to treat `edges[i][0]` as the parent of `edges[i][1]`.
The links have no direction (Example 2 lists `[1, 0]`), so the parent of each
station has to come from the traversal, not from the input order.

```python
from typing import List


def min_district_gap(loads: List[int], edges: List[List[int]]) -> int:
    n = len(loads)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = []
    stack = [0]
    while stack:
        u = stack.pop()
        order.append(u)
        for v in adj[u]:
            if not seen[v]:
                seen[v] = True
                parent[v] = u
                stack.append(v)

    sub = list(loads)
    for u in reversed(order):
        if parent[u] != -1:
            sub[parent[u]] += sub[u]

    total = sub[0]
    return min(abs(total - 2 * sub[u]) for u in range(1, n))
```

## Walkthrough (Example 1)

Rooted at `0`: `sub = [28, 11, 12, 2, 6, 4]`, `total = 28`.
The differences for stations `1..5` are `|28 - 22| = 6`, `|28 - 24| = 4`,
`|28 - 4| = 24`, `|28 - 12| = 16`, `|28 - 8| = 20`. The minimum is `4`, from
station `2`, which is the link `0 - 2`.

## Complexity

- **Time:** `O(n)`. Each station and each link is handled a constant number
  of times.
- **Space:** `O(n)` for the adjacency list, the parent array, the visit order
  and the subtree sums.

## Verification

This code passes all six self-check cases in the challenge stubs (the three
examples, all-zero loads, a reversed and shuffled edge list, and a
99,999-station chain). It also matched a brute-force checker (remove each link,
flood-fill one side) on 3,000 random trees with up to 9 stations.
