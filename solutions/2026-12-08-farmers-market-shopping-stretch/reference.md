# Farmers Market Shopping Stretch — Reference Solution

## Approach

**1. Only stall positions matter as endpoints.** Take any stretch `[L, R]`
that works. Move `L` right to the first stall inside it, and move `R` left to
the last stall inside it. The stretch still has exactly the same stalls, and
it got no longer. So some optimal stretch starts and ends at stalls. Because
`positions` is sorted, the stalls inside such a stretch form a contiguous
block of indices `left..right`, and it costs `positions[right] - positions[left]`.

Stalls that share a mile marker cause no trouble. A block of indices may
leave out a stall at the same position as one of its ends, but that only
means the block counts fewer stalls than the stretch really holds. The true
stretch is at least as good, and the block that does include every stall at
those positions is also checked. So the minimum over blocks is the true answer.

**2. Sliding window.** Keep `have[t]`, the number of kind-`t` stalls in the
current block, and `satisfied`, the number of kinds with `need[t] > 0` and
`have[t] >= need[t]`. Let `required` be the number of kinds with `need[t] > 0`.

- Move `right` forward one stall at a time and add it to the window. A kind
  becomes satisfied at the exact moment `have[t]` climbs to `need[t]`.
- While all `required` kinds are satisfied, the window `left..right` is a
  valid plan. Record its length, then drop stall `left` and move `left`
  forward. A kind stops being satisfied at the exact moment `have[t]` drops
  below `need[t]`.

This is correct because of monotonicity. If the block `left..right` works,
every larger block works too. So for each `right`, the loop shrinks `left`
as far as it can, which finds the shortest valid block ending at `right`.
`left` never needs to move back. A block that failed with a smaller `left`
fails with a larger one too.

**3. Edge cases.** If `required == 0`, the list is empty and the answer is
`0`. If the window is never valid, `best` stays `-1`.

## Code (Python)

```python
from typing import List


def min_walk_distance(positions: List[int], types: List[int], need: List[int]) -> int:
    k = len(need)
    required = sum(1 for t in range(k) if need[t] > 0)
    if required == 0:
        return 0

    have = [0] * k
    satisfied = 0
    best = -1
    left = 0

    for right in range(len(positions)):
        t = types[right]
        have[t] += 1
        if need[t] > 0 and have[t] == need[t]:
            satisfied += 1

        while satisfied == required:
            dist = positions[right] - positions[left]
            if best == -1 or dist < best:
                best = dist
            u = types[left]
            if need[u] > 0 and have[u] == need[u]:
                satisfied -= 1
            have[u] -= 1
            left += 1

    return best
```

## Complexity

- **Time:** `O(n + k)`. Each stall enters the window once and leaves at
  most once, and building `have` and counting `required` take `O(k)`.
- **Space:** `O(k)` for the `have` counters.

## Verification

This code passes all 8 self-check cases in `solution.py`, including the
100,000-stall cases. It also matched a brute-force checker on 20,000 random
small inputs. The checker tries every pair of stall positions as `[L, R]`,
and the inputs include repeated positions and `need` values of 0 to 3.
