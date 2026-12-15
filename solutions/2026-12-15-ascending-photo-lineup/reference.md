# Ascending Photo Lineup — Reference Solution

## Approach

**One pass with a "last kept" pointer.**

Everyone is compared with the most recent person who stayed, so that person is
the only state you need. Keep a pointer `last` to them. It starts at `head`,
because the front person always stays.

Walk `cur` over the rest of the list:

1. If `cur.val >= last.val`, this person stays. Link them directly after the
   last person who stayed (`last.next = cur`), then move `last` to `cur`.
   Anyone between the two is skipped by that link.
2. Otherwise this person steps out. Do nothing. `last` keeps its value, so the
   next person is still compared with the same height.

When the walk ends, set `last.next = None`. Without this, a run of removed
people at the very end would still hang off the last person who stayed (for
example `[3, 1]` would come back as `[3, 1]`).

**Why it is correct.** The rule is defined one person at a time, using only
"the most recent person who stayed". `last` is that person at every step: it
changes only when someone stays. Each decision therefore matches the rule
exactly. The kept nodes are linked in the order they are visited, so their
relative order is preserved.

**The trap (Example 3).** Comparing `cur.val` with the node originally in
front of it (`prev.val`) gives `[5, 2, 3, 4, 6]` for `[5, 1, 2, 3, 4, 6]`,
which is wrong. The comparison must be against `last`.

## Code (Python)

```python
from typing import Optional


class ListNode:
    def __init__(self, val: int = 0, next: "Optional[ListNode]" = None):
        self.val = val
        self.next = next


def ascending_lineup(head: Optional[ListNode]) -> Optional[ListNode]:
    if head is None:
        return None

    last = head          # most recent person who stayed
    cur = head.next
    while cur is not None:
        if cur.val >= last.val:
            last.next = cur  # skip everyone who stepped out in between
            last = cur
        cur = cur.next

    last.next = None     # cut off any trailing people who stepped out
    return head
```

## Complexity

- **Time:** `O(n)`. Each node is visited once.
- **Space:** `O(1)` extra. Only two pointers are used, and nodes are relinked
  in place.

## Follow-up notes

1. *Keep a person only if nobody behind them is strictly taller.* Reverse the
   list, then apply the same one-pass filter as above (a node stays if it is
   `>=` the last kept node, because "behind" has become "in front"). Reverse
   the result back. That is three `O(n)` passes with `O(1)` extra space. A
   monotonic stack also works, but it uses `O(n)` space.
2. *Also return the people who stepped out.* Keep a second tail pointer for a
   "removed" list behind a dummy node. Append each node that steps out to it,
   and set both tails' `next` to `None` at the end.
