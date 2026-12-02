# Cheapest Combo Meals — Reference Solution

## Approach

Sort both menus: `a = sorted(mains)`, `b = sorted(sides)`. Picture the
`n x m` grid of combo prices `a[i] + b[j]`. Every row (one main) is
non-decreasing from left to right, so the grid is really `n` sorted lists,
and we want the first `k` values of their merge. That is a k-way merge with
a min-heap.

1. **Clamp `k`.** If `k > n * m`, set `k = n * m` so that every combo is
   returned.
2. **Seed the heap** with the first entry of each row, `(a[i] + b[0], i, 0)`.
   Only the first `k` rows matter: rows are sorted by `a[i]`, so row `i`'s
   cheapest combo is beaten by the cheapest combo of each of the `i` rows
   above it. A row with index `>= k` therefore can't contribute to the
   `k` cheapest. This keeps the heap at `O(min(n, k))` entries.
3. **Pop `k` times.** Each pop gives the next-cheapest remaining combo
   `(price, i, j)`. Append `price`, and if row `i` has another side, push
   `(a[i] + b[j + 1], i, j + 1)`. Every pop pushes at most one entry, so the
   heap never grows past its starting size.

Duplicate prices need no special handling. Each heap entry is a distinct
`(i, j)` cell, so identical prices from different items are counted
separately, as the problem requires.

## Python

```python
import heapq
from typing import List


def cheapest_combos(mains: List[int], sides: List[int], k: int) -> List[int]:
    a = sorted(mains)
    b = sorted(sides)
    k = min(k, len(a) * len(b))
    # Seed one "frontier" entry per main (only the first k mains can matter),
    # each paired with the cheapest side.
    heap = [(a[i] + b[0], i, 0) for i in range(min(len(a), k))]
    heapq.heapify(heap)
    result = []
    while len(result) < k:
        price, i, j = heapq.heappop(heap)
        result.append(price)
        if j + 1 < len(b):
            heapq.heappush(heap, (a[i] + b[j + 1], i, j + 1))
    return result
```

## Complexity

- **Time:** `O(n log n + m log m + k log min(n, k))` for sorting plus `k`
  heap pops and pushes. This meets the follow-up bound and never touches the
  up-to-`10^10` combos that are not part of the answer.
- **Space:** `O(n + m)` for the sorted copies (the inputs are left
  unchanged), `O(min(n, k))` for the heap, and `O(k)` for the output.

## Verification

Checked against all six self-check cases in `solution.py` (the three examples
plus a single combo, an all-equal-price menu with `k = n * m`, and a menu
where one cheap main supplies most of the answer). Also checked against a
brute-force "build every combo, sort, take `k`" on 20,000 random menus (up to
8 x 8, prices drawn from narrow ranges to force many ties, `k` up to `n * m + 5`),
confirming each time that the inputs were left unchanged. A
`10^5 x 10^5`, `k = 10^4` instance ran in about 0.1 s.
