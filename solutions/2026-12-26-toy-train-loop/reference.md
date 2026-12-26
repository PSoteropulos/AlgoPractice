# Toy Train Loop — Reference Solution

## Approach

**Lay the track piece by piece and undo each choice.** The state is the
current cell, the heading, how many pieces of each kind are left, and the set
of filled cells. At each cell, try every kind that is still in the box, step
into the next cell, recurse, then empty that cell again.

At most three branches exist per cell, one per kind. Identical pieces are
handled by counts, so no string is ever built twice.

**Closing the loop.** The start cell counts as filled from the beginning, so
the track can never pass through it. Only the last piece is allowed to lead
into it, and it must do so heading east.

**Pruning.** Two checks remove most of the work:

- *Turn count.* A closed track that never crosses itself makes exactly one
  full turn, either all the way left or all the way right. That is four more
  curves one way than the other, so `|left - right|` must be `4`. Everything
  else returns `0` immediately.
- *Distance home.* If the next cell is `d` steps from the start (counting rows
  plus columns) and fewer than `d` pieces remain, the track cannot get back.
  Stop there.

**Headings.** With rows growing southward, east is `(0, 1)`. A left turn maps
`(dr, dc)` to `(-dc, dr)`, and a right turn maps it to `(dc, -dr)`.

## Code (Python)

```python
def count_train_loops(straight: int, left: int, right: int) -> int:
    if abs(left - right) != 4:
        return 0  # a loop that never crosses itself makes exactly one full turn

    used = {(0, 0)}

    # A piece is about to be placed in cell (r, c), entered with heading (dr, dc).
    def place(r: int, c: int, dr: int, dc: int, s: int, l: int, t: int) -> int:
        total = 0
        after = s + l + t - 1  # pieces still in the box once this one is down
        for kind, count in enumerate((s, l, t)):
            if count == 0:
                continue
            if kind == 0:
                ndr, ndc = dr, dc
            elif kind == 1:
                ndr, ndc = -dc, dr
            else:
                ndr, ndc = dc, -dr
            nr, nc = r + ndr, c + ndc
            if after == 0:
                total += (nr, nc, ndr, ndc) == (0, 0, 0, 1)
                continue
            if (nr, nc) in used or abs(nr) + abs(nc) > after:
                continue
            used.add((nr, nc))
            total += place(nr, nc, ndr, ndc,
                           s - (kind == 0), l - (kind == 1), t - (kind == 2))
            used.remove((nr, nc))
        return total

    return place(0, 0, 0, 1, straight, left, right)
```

## Complexity

Let `n = straight + left + right`.

- **Time:** `O(3^n)` as a simple upper bound. Fixed piece counts, filled
  cells, and the distance check keep the real search far smaller: the worst
  18-piece input takes under a second in Python.
- **Space:** `O(n)` for the filled cells and the recursion stack.

## Follow-up notes

1. *Turn count.* This is the first pruning rule above. A figure-eight such as
   `LLLLRRRR` has a turn count of zero, but it has to cross or touch itself.
2. *Counting shapes.* Every string of one shape is a rotation of the others,
   meaning some letters are moved from the front to the back. Replace each
   valid string by its alphabetically smallest rotation and count the distinct
   results. This treats rotated shapes as equal but keeps mirror images apart.
   The direction of travel needs no special care, because reversing it swaps
   `L` and `R`, which changes the piece counts (`left` and `right` are never
   equal in a valid loop).
