# Lazy Susan Spin — Reference Solution

## Approach

**Ask which spins suit each guest, not which guests suit each spin.**

Guest `i`'s dish lands exactly in front of them when
`(want[i] + r) % n == i`, which means `r = (i - want[i]) mod n`. Call this
spin `center`. Each extra step moves the dish one seat further away, so a
guest with reach `k` is happy for the spins from `center - k` to `center + k`,
taken around the circle.

So each guest contributes one circular range of spins, and the task is to
find the spin covered by the most ranges.

**Adding ranges cheaply.** Use a difference array: to add 1 to every spin in
`[lo, hi]`, do `diff[lo] += 1` and `diff[hi + 1] -= 1`. After all guests are
processed, the running sum of `diff` at `r` is the number of happy guests for
spin `r`.

**Two circular details.**

- *The range covers the whole table.* The range holds `2k + 1` spins. If that
  is at least `n`, the guest is always happy, so add 1 to a separate `always`
  counter. Skipping this check is the classic mistake: the range would overlap
  itself and count the same guest twice for some spins.
- *The range wraps past `n - 1`.* Let `lo = (center - k) mod n` and
  `hi = (center + k) mod n`. If `lo > hi`, the range is really `[lo, n - 1]`
  plus `[0, hi]`. The updates at `lo` and `hi + 1` stay the same, and one
  extra `diff[0] += 1` starts the second piece.

**Ties.** Scan `r` from `0` upward and replace the best only when the count is
strictly larger. The smallest best spin is then kept automatically.

## Code (Python)

```python
from typing import List


def lazy_susan_spin(want: List[int], reach: List[int]) -> List[int]:
    n = len(want)
    diff = [0] * (n + 1)
    always = 0

    for i in range(n):
        k = reach[i]
        if 2 * k + 1 >= n:
            always += 1
            continue
        center = i - want[i]
        lo = (center - k) % n  # Python's % is never negative here
        hi = (center + k) % n
        diff[lo] += 1
        diff[hi + 1] -= 1
        if lo > hi:  # the range wraps around to spin 0
            diff[0] += 1

    best_spin, best_happy = 0, -1
    happy = always
    for r in range(n):
        happy += diff[r]
        if happy > best_happy:
            best_spin, best_happy = r, happy
    return [best_spin, best_happy]
```

In TypeScript, C#, Java, and Go, `%` can return a negative number, so
normalize with `((x % n) + n) % n`.

## Complexity

- **Time:** `O(n)`: constant work per guest, then one scan over the spins.
- **Space:** `O(n)` for the difference array.

## Follow-up notes

1. *Turning either way.* A spin of `r` clockwise equals `n - r`
   counterclockwise, so its cost is `min(r, n - r)`. The counts do not change.
   In the final scan, break ties by the smallest cost instead of the smallest
   `r`.
2. *Changing minds.* Use a segment tree over spins that supports "add a value
   to a range" and "maximum of the whole array". An update removes the guest's
   old range (add `-1`) and inserts the new one (add `+1`), splitting each
   range in two if it wraps. That costs `O(log n)` per update, and the root
   always holds the best `happy` value.
