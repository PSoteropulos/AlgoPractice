# Thermostat Swing Total — Reference Solution

## Approach

**1. Split the sum.** The swing of a window is `max - min`, so

```
sum of swings = (sum over windows of max) - (sum over windows of min)
```

We compute the two sums separately with the same technique.

**2. Count contributions instead of windows.** There are `O(n^2)` windows,
but only `n` readings. For each index `i`, count how many windows have
`readings[i]` as their maximum. If that count is `c_i`, then the sum of
window maxima is `sum(readings[i] * c_i)`.

Index `i` is the maximum of window `l..r` when `l <= i <= r` and nothing in
`l..r` beats `readings[i]`. So `l` can move left from `i` until it hits a
bigger reading, and `r` can move right until it hits a bigger reading. If
`left[i]` is the number of choices for `l` and `right[i]` is the number of
choices for `r`, then `c_i = left[i] * right[i]`.

**3. Break ties so each window is counted once.** In `[7, 7]` both 7s are
"the maximum". To credit each window to exactly one index, use a
non-symmetric rule. Extend left only past readings that are **strictly
smaller**, and extend right past readings that are **smaller or equal**. Then
a window's maximum is credited to the **leftmost** index that holds the max
value. (For the minimum, flip every comparison.)

**4. Monotonic stacks find the boundaries.** `left[i] = i - p`, where `p` is
the nearest index to the left with `readings[p] >= readings[i]` (or `-1`).
`right[i] = q - i`, where `q` is the nearest index to the right with
`readings[q] > readings[i]` (or `n`). Both are "nearest greater" queries. A
stack that keeps indices in decreasing order of value answers all of them in
one pass each: every index is pushed once and popped at most once.

## Code (Python)

```python
from typing import Callable, List


def total_swing(readings: List[int]) -> int:
    n = len(readings)

    def sum_of_extremes(beats: Callable[[int, int], bool]) -> int:
        # beats(a, b) is True when value a strictly beats value b
        # (a > b for maxima, a < b for minima).
        left = [0] * n
        stack: List[int] = []
        for i in range(n):
            # Pop everything that readings[i] strictly beats. What is left on
            # top (if anything) is the nearest index to the left that ties or
            # beats readings[i], and that index stops the left extension.
            while stack and beats(readings[i], readings[stack[-1]]):
                stack.pop()
            left[i] = i - (stack[-1] if stack else -1)
            stack.append(i)

        right = [0] * n
        stack = []
        for i in range(n - 1, -1, -1):
            # Pop everything that does not strictly beat readings[i] (it is
            # tied with it or worse). The top is then the nearest index to
            # the right that strictly beats readings[i].
            while stack and not beats(readings[stack[-1]], readings[i]):
                stack.pop()
            right[i] = (stack[-1] if stack else n) - i
            stack.append(i)

        return sum(readings[i] * left[i] * right[i] for i in range(n))

    return sum_of_extremes(lambda a, b: a > b) - sum_of_extremes(lambda a, b: a < b)
```

## Worked check (Example 2)

For `readings = [9, 7, 7, 3]`:

| i | value | max: left x right | max credit | min: left x right | min credit |
|---|-------|-------------------|------------|-------------------|------------|
| 0 | 9     | 1 x 4             | 36         | 1 x 1             | 9          |
| 1 | 7     | 1 x 3             | 21         | 2 x 2             | 28         |
| 2 | 7     | 1 x 2             | 14         | 1 x 1             | 7          |
| 3 | 3     | 1 x 1             | 3          | 4 x 1             | 12         |

The window `[7, 7]` is credited only to index 1 (the leftmost 7), both as a
maximum and as a minimum, because index 2's left extension stops at the
equal 7. Sum of maxima = `74`, sum of minima = `56`, answer = `74 - 56 = 18`.

## Complexity

- **Time:** `O(n)`. Each of the four stack passes pushes and pops every
  index at most once.
- **Space:** `O(n)` for the stacks and the `left` / `right` arrays.

The largest possible answer is below `(n^2 / 2) * 10^4 = 5 * 10^13`, which
fits in a 64-bit integer and is also exact as a double (below `2^53`), so
TypeScript's `number` is safe. Each single term `readings[i] * left[i] *
right[i]` is at most `10^4 * 2.5 * 10^9`, also safe.
