# Distinct Pastry Trays — Reference Solution

## Approach

**Greedy after sorting in descending order.**

Process trays from the fullest to the emptiest, and track `allowed`: the
largest count the current tray may keep without matching a tray already
handled. At the start, `allowed` is unbounded.

For each tray with `c` pastries:

1. Keep `keep = min(c, allowed)` pastries. Remove the other `c - keep`.
2. The next tray must stay strictly below this one, so set
   `allowed = max(keep - 1, 0)`. Once `allowed` reaches `0`, every remaining
   tray is emptied. That is legal, because the rule ignores empty trays.

**Why it is optimal.** Sort the counts as `c1 >= c2 >= ... >= cn`, and let
`g1, g2, ...` be the values the greedy keeps. Take any valid final layout
`f1, f2, ...` (indexed in the same sorted order).

1. *Exchange.* If `ci >= cj` but `fi < fj`, swap the two final values. Both
   stay within their trays (`fj <= cj <= ci` and `fi < fj <= cj`), the layout
   stays valid, and the total kept is unchanged. So we may assume the final
   values never increase along the sorted order. Then the non-empty ones
   strictly decrease.
2. *Induction.* `f1 <= c1 = g1`. If `f(k-1) <= g(k-1)`, then `fk` is either `0`
   or at most `min(ck, f(k-1) - 1) <= min(ck, g(k-1) - 1)`. Either way,
   `fk <= max(min(ck, g(k-1) - 1), 0) = gk`.

So every tray keeps at most what the greedy keeps. The greedy therefore keeps
the most pastries in total and removes the fewest.

**Why not the one-at-a-time approach?** Lowering each tray one step at a time
until it reaches a free value can take `O(n^2)` steps (for example, `10^5` trays
of `10^9`). It can also take `O(max count)` steps on the way down. Sorting
avoids both, because each tray's final value comes straight from the previous
tray's value.

```python
from typing import List


def min_pastries_removed(counts: List[int]) -> int:
    allowed = float("inf")
    removed = 0
    for c in sorted(counts, reverse=True):
        keep = min(c, allowed)
        removed += c - keep
        allowed = max(keep - 1, 0)
    return removed
```

## Complexity

- **Time:** `O(n log n)` for the sort, plus `O(n)` for the single pass.
- **Space:** `O(n)` for the sorted copy, or `O(1)` extra if sorting in place
  is allowed.

The answer can reach about `n^2 / 2 ≈ 5 · 10^9`, so C#, Java and Go use a
64-bit accumulator.

The solution was checked against a brute force that tries every possible final
layout, on 3,000 random small inputs. It also passes all self-check cases in
`challenges/2026-12-14-distinct-pastry-trays/`, including the `10^5 × 10^9`
case.
