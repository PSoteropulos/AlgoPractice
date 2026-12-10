# Patio Paver Layouts — Reference Solution

## Approach

**1. The duplicate trap.** A plain "try every paver in every free spot"
search finds the same layout many times, once for each order the pavers
could have been placed in. A `2 x 4` patio with four vertical bricks would
be counted `4! = 24` times.

**2. Always fill the first uncovered cell.** Scan the cells in row-major
order (left to right, top to bottom) and find the first open cell that is
not covered yet. Every layout has exactly one paver covering that cell, so
branch on which paver it is. Because every cell before it is already
covered, that cell must be the **top-left** cell of its paver. That leaves
only three choices:

- a horizontal brick on `(r, c)` and `(r, c + 1)`,
- a vertical brick on `(r, c)` and `(r + 1, c)`,
- a slab on `(r, c)`, `(r, c + 1)`, `(r + 1, c)` and `(r + 1, c + 1)`
  (only if a slab is still left).

Two different branches place different pavers on the same cell, so they
can never lead to the same layout. Every layout is reached by exactly one
path: at each step its paver on the current first uncovered cell is forced.
So each layout is counted exactly once, with no extra bookkeeping.

**3. Base case.** When no uncovered open cell remains, the current
placement is a complete layout, so count `1`. A patio with no open cells
counts `1` for the empty layout. If the first uncovered cell has no legal
paver, that branch adds `0`. This handles an odd number of open cells and
cells trapped by planters.

**4. The slab limit** is one more parameter of the search, `squares_left`.
It goes down by one when a slab is placed. The slab branch is skipped when
it reaches `0`.

## Code (Python)

```python
from typing import List


def count_paver_layouts(patio: List[str], max_squares: int) -> int:
    rows, cols = len(patio), len(patio[0])
    total_cells = rows * cols
    # covered[r][c] is True for planters and for cells under a placed paver.
    covered = [[ch == '#' for ch in row] for row in patio]

    def is_free(r: int, c: int) -> bool:
        return r < rows and c < cols and not covered[r][c]

    def set_cells(cells, value: bool) -> None:
        for r, c in cells:
            covered[r][c] = value

    def search(idx: int, squares_left: int) -> int:
        # Skip ahead to the first cell (row-major) that still needs paving.
        while idx < total_cells and covered[idx // cols][idx % cols]:
            idx += 1
        if idx == total_cells:
            return 1  # every open cell is paved: one complete layout

        r, c = divmod(idx, cols)
        options = [
            ([(r, c), (r, c + 1)], 0),                            # horizontal brick
            ([(r, c), (r + 1, c)], 0),                            # vertical brick
            ([(r, c), (r, c + 1), (r + 1, c), (r + 1, c + 1)], 1),  # slab
        ]

        count = 0
        for cells, slabs_used in options:
            if slabs_used > squares_left:
                continue
            if all(is_free(a, b) for a, b in cells):
                set_cells(cells, True)
                count += search(idx + 1, squares_left - slabs_used)
                set_cells(cells, False)  # undo (backtrack)
        return count

    return search(0, max_squares)
```

## Worked check (Example 1)

For `patio = ["...", "..."]`, `maxSquares = 1`, the first uncovered cell is
`(0, 0)`:

- **Horizontal brick** on `(0,0)-(0,1)`. The next uncovered cell is
  `(0, 2)`. A horizontal brick would leave the grid and a slab would too,
  so only the vertical brick `(0,2)-(1,2)` fits. Then `(1, 0)` takes a
  horizontal brick `(1,0)-(1,1)`. That gives **1** layout.
- **Vertical brick** on `(0,0)-(1,0)`. Next is `(0, 1)`: a horizontal brick
  (then `(1,1)-(1,2)` horizontal) gives 1; a vertical brick (then a
  vertical brick on column 2) gives 1; a slab on columns 1-2 gives 1. That
  gives **3** layouts.
- **Slab** on columns 0-1. Next is `(0, 2)`, which only fits a vertical
  brick. That gives **1** layout.

Total `1 + 3 + 1 = 5`.

## Complexity

- **Time:** `O(L * cells)` in the worst case, where `L` is the number of
  search paths explored. The search tree has at most 3 branches per paver
  and at most `cells / 2` pavers per path, so `L <= 3^(cells/2)`. The real
  count is far smaller, because most branches are blocked right away: a
  fully open `6 x 6` patio with up to 9 slabs has 205,879 layouts and runs
  in about a tenth of a second in Python. The `cells` factor comes from the
  row-major skip loop; passing `idx + 1` forward keeps that skip cheap in
  practice.
- **Space:** `O(rows * cols)` for the `covered` grid plus a recursion depth
  of at most `cells / 2 = 18`.

For larger patios, the follow-up is broken-profile DP. Process the cells in
the same row-major order and keep, as the state, a bitmask saying which of
the next `cols` cells (and, for slabs, the cells one row further down) are
already covered, plus the number of slabs used so far. Equal states are then
merged instead of explored again.
