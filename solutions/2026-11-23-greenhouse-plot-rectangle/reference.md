# Greenhouse Plot Rectangle — Reference Solution

## Approach

First, the threshold is a red herring for the algorithm: mark each cell as
usable (`fertility >= threshold`) or not, and the task becomes "largest
all-usable rectangle in a binary grid".

**Fix the bottom row of the bed.** Process the grid one row at a time and keep,
for every column `c`, `heights[c]` = the number of consecutive usable cells
ending at the current row in column `c` (reset to `0` on an unusable cell).
Any bed whose bottom edge lies on this row and spans columns `[L, R]` can be at
most `min(heights[L..R])` tall. So, for each row, the question is exactly the
classic **largest rectangle in a histogram** with bar heights `heights`.

**Largest rectangle in a histogram with a monotonic stack.** For each bar, the
widest rectangle using that bar's full height extends left and right until the
first strictly shorter bar on each side. Keep a stack of column indices whose
heights are non-decreasing from bottom to top. When a bar of height `h` arrives
and the top of the stack has height `>= h`, the top bar can no longer extend to
the right: pop it. Its right boundary is the current column `c` (exclusive) and
its left boundary is just past the new top of the stack (or column `0` if the
stack is empty). Its area is `heights[top] * (c - left)`. A sentinel bar of
height `0` after the last column flushes the stack.

Popping on `>=` (not just `>`) is safe with equal heights: the earlier of two
equal bars is popped with a width that is too short, but the later one, still
on the stack, is popped afterwards with the full width, so the maximum is
still found.

Common pitfalls:

- Taking only the widest usable run per row, or the tallest usable run per
  column, misses square-ish beds (Example 3 shows this: the best single row
  gives `5`, the answer is `9`).
- Forgetting the sentinel (or a final flush), so bars still on the stack at the
  end of the row are never measured.
- Getting the left boundary wrong after a pop: it is `stack[-1] + 1` from the
  stack *after* popping, not the popped index itself.

## Code (Python)

```python
from typing import List


def largest_plot_area(fertility: List[List[int]], threshold: int) -> int:
    cols = len(fertility[0])
    heights = [0] * cols
    best = 0

    for row in fertility:
        # Update the usable-column heights ending at this row.
        for c, value in enumerate(row):
            heights[c] = heights[c] + 1 if value >= threshold else 0

        # Largest rectangle in the histogram `heights`.
        stack = []  # column indices, heights non-decreasing
        for c in range(cols + 1):
            h = heights[c] if c < cols else 0  # sentinel flushes the stack
            while stack and heights[stack[-1]] >= h:
                top = stack.pop()
                left = stack[-1] + 1 if stack else 0
                best = max(best, heights[top] * (c - left))
            stack.append(c)

    return best
```

## Complexity

- **Time:** `O(m * n)`. Each row updates `n` heights, and within a row every
  column index is pushed and popped at most once.
- **Space:** `O(n)` for `heights` and the stack.

## Verification

Checked against all self-check cases in the challenge folder (examples plus
edge cases, including a 200 x 200 fully usable grid) and against a brute force
that tries every rectangle on 20,000 random grids up to 6 x 6.
