# Reference: Ridge Trail Free Pass

## Approach

This is a **tree DP with one extra bit of state** (has the pass been used yet?).

For each station `v`, define two values for the best hike that **starts at `v`**:

- `f0[v]`: the best score when the pass may **not** be used (already spent).
- `f1[v]`: the best score when the pass is **still available** (use it at most once).

A hike starting at `v` either stops at `v` or continues into exactly one child.
Continuing is optional, so a child only helps when its value is positive. Let
`b0 = max(0, max f0[c])` and `b1 = max(0, max f1[c])` over the children `c` of `v`
(both are `0` for a leaf). Then

```
f0[v] = values[v] + b0
f1[v] = max( 0 + b0,              # spend the pass on v itself
             values[v] + b1 )     # keep the pass for further down
```

The answer is the maximum of `f1[v]` over every station `v` (the hike can start
anywhere). It is never negative, because spending the pass on a one-station
hike already gives `0`.

Children must be finished before their parent. Because parent indices are not
sorted and the tree can be a 100000-station chain, we build child lists, get a
BFS order from the root without recursion, and process it **in reverse**.

## Code (Python)

```python
from typing import List


def best_hike(parent: List[int], values: List[int]) -> int:
    n = len(parent)
    children = [[] for _ in range(n)]
    for v in range(1, n):
        children[parent[v]].append(v)

    order = [0]                      # BFS order: every parent comes before its children
    for v in order:
        order.extend(children[v])

    f0 = [0] * n                     # best hike from v, pass already spent
    f1 = [0] * n                     # best hike from v, pass still available
    best = 0
    for v in reversed(order):        # children are finished before their parent
        b0 = max((f0[c] for c in children[v]), default=0)
        b1 = max((f1[c] for c in children[v]), default=0)
        b0, b1 = max(b0, 0), max(b1, 0)
        f0[v] = values[v] + b0
        f1[v] = max(b0, values[v] + b1)
        best = max(best, f1[v])
    return best
```

## Complexity

- **Time:** `O(n)`: each station is visited once and each parent-child link
  is looked at once.
- **Space:** `O(n)` for the child lists, the BFS order and the two DP arrays.

## Notes

- With `k` passes, the state becomes `f_j[v]` for `j = 0..k` passes still
  available: `f_j[v] = max(values[v] + b_j, b_{j-1})`, which takes `O(n * k)`.
- If hikes could bend through a station (go up one branch and down another),
  you would combine the two best child chains at each station, splitting the
  passes between them, the same way "maximum path sum" combines two branches.
