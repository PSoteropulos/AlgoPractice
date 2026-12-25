# Nested Gift Boxes — Reference Solution

## Approach

**A stack of open boxes.**

Boxes are sealed in the reverse of the order they were opened: the innermost
open box is always the next to be sealed. That is last in, first out, so keep
the open boxes on a stack with the innermost on top. For each open box, store:

- `own`: the weight of the box itself.
- `contents`: the total weight put inside it so far.

Then handle each log entry `e`:

- `e > 0`: push a new box with `own = e` and `contents = 0`.
- `e < 0`: add `-e` to the `contents` of the top box.
- `e == 0`: pop the top box. Its contents are now final, so count it if
  `contents > own`. If another box is still open, the sealed box sits
  directly inside it, so add `own + contents` to that box's `contents`.

Adding the full sealed weight to the parent is what makes this fast. Each
gift is added to one box only, and its weight moves outwards as part of a
single total each time a box is sealed. Adding every gift to all of the open
boxes would also be correct, but takes `O(n * depth)` time.

**The traps.**

- *Passing on only the gifts.* The contents include the inner boxes
  themselves, so pass on `own + contents`, not just `contents` (Example 1).
- *Counting ties.* The comparison is strict (Example 2).
- *No parent.* A box on the table has nothing around it, so check that the
  stack is not empty before passing its weight on.
- *Recursion.* A recursive version is natural, but `5 * 10^4` levels of
  nesting will overflow the call stack in several languages.

## Code (Python)

```python
from typing import List


def count_overstuffed(log: List[int]) -> int:
    open_boxes = []  # each entry is [own weight, contents weight]
    overstuffed = 0

    for e in log:
        if e > 0:
            open_boxes.append([e, 0])
        elif e < 0:
            open_boxes[-1][1] += -e
        else:
            own, contents = open_boxes.pop()
            if contents > own:
                overstuffed += 1
            if open_boxes:
                open_boxes[-1][1] += own + contents

    return overstuffed
```

## Complexity

- **Time:** `O(n)`. Each log entry takes constant work.
- **Space:** `O(d)`, where `d` is the deepest nesting, at most `n / 2`.

The total weight never exceeds `10^5 * 10^4 = 10^9` grams, so 32-bit integers
are enough.

## Follow-up notes

1. *One number per box.* Keep a running `total` of all the weight added so
   far, boxes and gifts alike. When opening a box of weight `e`, add `e` to
   `total`, then push `total + e`. When sealing, the contents weigh
   `total - (total just after opening)`, so the box is overstuffed exactly
   when `total` is greater than the popped number. Nothing has to be passed
   on to the parent.
2. *Boxes left open.* After the last entry, seal the remaining boxes from the
   innermost outwards, as if the log ended with one extra `0` for each of
   them. The order matters in the two-number version, because each box's
   weight must reach its parent before the parent is checked. In the
   one-number version any order works, since `total` no longer changes.
