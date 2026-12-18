# Choir Riser Leveling — Reference Solution

## Approach

**Sliding-window median with two heaps, lazy deletion, and running sums.**

1. **Why the median.** For a fixed set of heights, the total cost
   `sum |h - v|` as a function of `v` drops while more than half of the
   heights are above `v` and rises once more than half are below it. So a
   median is always optimal. For an even window, any `v` between the two
   middle heights ties, and those middle heights are integers, so the
   "integer `v`" rule never matters. Using the lower median `m`:

   `cost = (m * |low| - sum(low)) + (sum(high) - m * |high|)`

   where `low` is the smaller half of the window (including `m`) and `high`
   is the larger half.
2. **Two heaps.** Keep `low` as a max-heap and `high` as a min-heap, with
   every entry in `low` <= every entry in `high`, and
   `|low| = |high|` or `|high| + 1`. The top of `low` is then the median.
   Entries are `(height, index)` pairs, so equal heights still have a strict
   order and every entry is unique.
3. **Lazy deletion by index.** A heap cannot cheaply delete from the middle.
   When riser `i - k` leaves the frame, we only update the **live** size and
   sum of the half it belongs to (tracked in `in_low`). Its entry stays in the
   heap until it reaches the top, and `prune()` throws away any top entry
   whose index is left of the window. Because sizes and sums count only live
   risers, the stale entries never affect the answer.
4. **Each step:** account for the leaving riser, insert the new riser into
   the correct half, move tops across until the sizes are balanced again
   (pruning first so only live entries move), then read the median and
   apply the formula.

```python
import heapq
from typing import List


def min_leveling_costs(heights: List[int], k: int) -> List[int]:
    n = len(heights)
    low: List[tuple] = []   # max-heap of (-height, -index): the smaller half
    high: List[tuple] = []  # min-heap of (height, index): the larger half
    in_low = [False] * n    # which half each live riser currently belongs to
    low_size = high_size = 0
    low_sum = high_sum = 0
    answer: List[int] = []

    for i, h in enumerate(heights):
        start = i - k + 1  # risers with index < start have left the frame

        # 1. Account for the riser leaving the frame (its heap entry is
        #    deleted lazily, later, when it reaches the top).
        out = i - k
        if out >= 0:
            if in_low[out]:
                low_size -= 1
                low_sum -= heights[out]
            else:
                high_size -= 1
                high_sum -= heights[out]

        def prune() -> None:
            while low and -low[0][1] < start:
                heapq.heappop(low)
            while high and high[0][1] < start:
                heapq.heappop(high)

        # 2. Insert the new riser into the correct half.
        prune()
        if low and (h, i) < (-low[0][0], -low[0][1]):
            heapq.heappush(low, (-h, -i))
            in_low[i] = True
            low_size += 1
            low_sum += h
        else:
            heapq.heappush(high, (h, i))
            high_size += 1
            high_sum += h

        # 3. Rebalance so that low_size is high_size or high_size + 1.
        while low_size > high_size + 1:
            prune()
            nh, ni = heapq.heappop(low)
            heapq.heappush(high, (-nh, -ni))
            in_low[-ni] = False
            low_size -= 1; low_sum += nh   # nh is negative
            high_size += 1; high_sum -= nh
        while low_size < high_size:
            prune()
            hh, hi = heapq.heappop(high)
            heapq.heappush(low, (-hh, -hi))
            in_low[hi] = True
            high_size -= 1; high_sum -= hh
            low_size += 1; low_sum += hh

        # 4. Record the cost once the frame is full; the median is low's top.
        if i >= k - 1:
            prune()
            med = -low[0][0]
            answer.append(med * low_size - low_sum + high_sum - med * high_size)
    return answer
```

## Complexity

- **Time:** `O(n log n)`. Each riser is pushed onto a heap at most a few
  times (once on insert, plus moves during rebalancing) and popped at most
  as often, and each push/pop is `O(log n)`. Stale entries can make a heap
  grow beyond `k`, which is why the bound is `log n` rather than `log k`.
  (An indexed heap or a balanced BST with real deletion gives `O(n log k)`.)
- **Space:** `O(n)` for the heaps and the `in_low` array, plus the output.

## Verification

Before it was committed, this solution passed all 7 self-check cases in
`solution.py`, including a 100,000-riser input with `k = 50001` (about 0.2 s
in CPython) and a case whose answer needs 64 bits. It also matched a
brute-force checker on 4,000 random small inputs. The checker tried every
integer `v` between the window's minimum and maximum, so it did not assume
the median is optimal. A Go port of the same algorithm also passed all 7
cases in `solution.go`.

## Follow-up notes

1. **Squared cost:** the best real `v` is the window's **mean**, and the cost
   is `sum(h^2) - (sum h)^2 / k`. Both sums slide in `O(1)` per step, so no
   heap is needed at all. That is an `O(n)` solution.
2. **Arbitrary add/remove stream:** lazy deletion still works, but you can no
   longer tell whether an entry is stale from its index alone. Keep a hash map
   of "pending deletions" (value -> count), and when you remove a value,
   decide which half it is in by comparing it with the top of `low`. Sizes
   and sums are updated the same way as before.
