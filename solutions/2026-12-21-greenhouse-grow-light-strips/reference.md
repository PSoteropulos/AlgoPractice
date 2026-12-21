# Greenhouse Grow-Light Strips — Reference Solution

## Approach

**Binary search on the answer, with a greedy left-to-right check.**

Asking "what is the best minimum?" directly is hard. Asking a yes/no
question is much easier:

> Can every tray reach at least `T` using at most `k` strips?

This question is **monotone**: if level `T` is reachable, every lower level
is too (use the same strips). So binary search for the largest `T` that
answers "yes".

**Search range.** The answer is at least `min(light)` (use no strips) and at
most `min(light) + k` (a strip adds at most `1` to any one tray, including
the dimmest). The upper bound can be about `2 * 10^9`, so use 64-bit
integers.

**The greedy check for a fixed `T`.** Scan trays from left to right. When
you reach tray `j`, every tray to its left is already at `T` or more. If
tray `j` is still short by `need = T - current`, you must add `need` strips
that cover `j`. Among all legal starts that cover `j` (from `j - w + 1` up
to `min(j, n - w)`), the strips that reach **furthest right** are always at
least as useful, because everything to the left is already finished. So
start them at `s = min(j, n - w)`.

- Normally `s = j`, so the strips cover `j .. j + w - 1`.
- Near the right end, `s = n - w`, because a strip cannot hang off the bench.
  Those strips cover every remaining tray, so after this point no more are
  needed.

**Range-add in O(1).** Adding `need` to a whole block one tray at a time
would be `O(n * w)`. Instead, keep a running total `run` of the strips that
cover the current tray, plus a difference array `added`. Placing `need`
strips at `s` means `run += need` now (they cover `j`, since `s <= j`) and
`added[s + w] -= need` to remove them once the scan passes their end.

Stop early once `used > k`. This keeps the numbers small and saves time.

## Code (Python)

```python
from typing import List


def max_min_light(light: List[int], w: int, k: int) -> int:
    n = len(light)

    def feasible(target: int) -> bool:
        """Can every tray reach `target` with at most k strips?"""
        added = [0] * (n + 1)   # added[i]: change in active strips at tray i
        run = 0                 # strips currently covering tray j
        used = 0
        for j in range(n):
            run += added[j]
            cur = light[j] + run
            if cur < target:
                need = target - cur
                used += need
                if used > k:
                    return False
                start = min(j, n - w)   # reach as far right as possible
                run += need             # start <= j, so they cover j now
                added[start + w] -= need
        return True

    lo = min(light)          # always reachable
    hi = lo + k              # can never do better than this
    while lo < hi:
        mid = (lo + hi + 1) // 2   # round up so the loop always shrinks
        if feasible(mid):
            lo = mid
        else:
            hi = mid - 1
    return lo
```

## Complexity

- **Time:** `O(n log k)`. The binary search runs about `log2(k + 1) <= 30`
  rounds, and each check is one `O(n)` scan.
- **Space:** `O(n)` for the difference array.

## Why the greedy is correct (sketch)

Take any valid plan that reaches `T`. Process trays left to right. At the
first tray `j` where the plan uses a strip starting before `min(j, n - w)`
to cover a deficit that the greedy fills, slide that strip right to start at
`min(j, n - w)`. It still covers `j`. It stops covering only trays left of
`j`, which are already at `T` without it in the greedy's view. It may start
covering more trays on the right, which never hurts. Repeating this turns
any valid plan into the greedy plan without using more strips. So if any
plan works, the greedy works too.

## Follow-up notes

1. *Fewest strips for a target `T`.* That is exactly the `feasible` scan
   without the `k` limit: return `used` at the end. No binary search needed.
2. *A per-tray cap on new strips.* The "push it as far right as possible"
   rule can fail. Strips at `min(j, n - w)` might all pile up under the same
   trays and break a cap, while spreading them over several starts would
   have worked. Monotonicity in `T` still holds, so the binary search
   survives, but the check needs more care. You could place strips at the
   rightmost start that still has room under its cap, and track how much
   room is left with a sliding-window or segment-tree structure.
