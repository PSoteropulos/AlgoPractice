# Countdown Reel Loop — Reference Solution

## Approach

**Find a clip inside the loop with two pointers, then walk the loop once.**

1. Start `slow` and `fast` at the head. Each step moves `slow` by one clip and
   `fast` by two.
2. If `fast` runs off the end, the reel stops, so there is no loop. Return `0`.
3. Otherwise both pointers end up inside the loop. From then on, each step
   changes the gap from `fast` forward to `slow` by exactly one clip, so the
   gap must reach `0` within one pass of the loop. `fast` cannot jump over
   `slow`.
4. The clip where they meet is in the loop, though it is not necessarily the
   loop's first clip. That does not matter here: starting from **any** clip in
   the loop and walking until you return to it visits every loop clip exactly
   once. Add up `val` along the way.

Compare nodes by identity (`is` in Python), never by `val`, because different
clips can have the same length.

```python
from typing import Optional


class ListNode:
    def __init__(self, val: int = 0, next: "Optional[ListNode]" = None):
        self.val = val
        self.next = next


def loop_duration(head: Optional[ListNode]) -> int:
    slow = fast = head
    while fast is not None and fast.next is not None:
        slow = slow.next
        fast = fast.next.next
        if slow is fast:
            # slow is somewhere inside the loop: walk around it once.
            total = slow.val
            cur = slow.next
            while cur is not slow:
                total += cur.val
                cur = cur.next
            return total
    return 0
```

## Complexity

- **Time:** `O(n)`. `slow` takes at most `n` steps before the meeting, and the
  walk around the loop takes at most `n` more.
- **Space:** `O(1)`.

The largest possible answer is `10^5 * 10^4 = 10^9`, which fits in a 32-bit
signed integer.

## Follow-up notes

1. *`O(1)` space.* The solution above already does this. The `O(n)`-space
   version stores visited nodes in a set, and the first repeated node is the
   start of the loop.
2. *Seconds before the loop first starts.* After the pointers meet, start a
   new pointer at the head and move it and `slow` one clip at a time. They
   meet at the loop's first clip. Add up `val` for each clip the new pointer
   leaves behind.

   This works because when the pointers met, `slow` had taken `s` steps and
   `fast` had taken `2s`, so the difference `s` is a multiple of the loop
   length. If the loop starts `m` clips after the head, then after `m` more
   steps `slow` is `s + m` steps from the head, which is the same clip as `m`
   steps from the head: the loop's first clip. The two pointers cannot meet
   earlier, because until then the new pointer is still outside the loop.

The solution was checked against 20,000 random reels of 0 to 12 clips. It also
passes all self-check cases in `challenges/2026-12-31-countdown-reel-loop/`.
