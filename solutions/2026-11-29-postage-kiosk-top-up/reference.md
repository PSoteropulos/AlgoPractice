# Reference: Postage Kiosk Top-Up

## Approach

Track the **reach** `r`: the drawer can pay every amount `0..r` exactly. Start
with `r = 0`.

**Key fact.** If the drawer can pay `0..r` and you add a stamp of value `v`
with `v <= r + 1`, it can pay `0..r + v`: amounts up to `r` work as before, and
any amount in `r+1 .. r+v` is `v` plus something in `0..r`. If every stamp you
have left is bigger than `r + 1`, the amount `r + 1` can never be paid. So in
sorted order, each useful stamp must be at most `1 +` (the total of the stamps
before it).

That gives a greedy, always looking at the first gap `r + 1`:

1. If the smallest unused drawer stamp is `<= r + 1`, use it for free:
   `r += stamps[i]`.
2. Otherwise you must buy. Buy the **largest kiosk value `d <= r + 1`**. If no
   kiosk value is that small, return `-1`.

**Why buying the largest is safe.** Larger reach is never worse. With the same
leftover drawer stamps, anything you can do from reach `r` you can also do from
any reach `r' >= r`. Every solution has to put *some* stamp at most `r + 1` at
this point. A drawer stamp is free, so step 1 is right. Otherwise it is a
purchase, and the largest allowed value gives the largest new reach for the
same cost.

**Batching (what makes it Hard).** With `shop = [1]` and `target = 10^9`, the
greedy buys a billion stamps one at a time, which is far too slow. But the
greedy keeps buying the *same* `d` until one of three things happens:

- `r >= target` (done),
- `r + 1 >= stamps[i]` (the next drawer stamp becomes usable), or
- `r + 1 >= shop[j + 1]` (a bigger kiosk value becomes allowed).

Let `limit` be the smallest of `target`, `stamps[i] - 1` and `shop[j + 1] - 1`.
Then buy `c = ceil((limit - r) / d)` copies of `d` at once. Each batch either
finishes, uses a drawer stamp next, or moves the kiosk pointer forward. So
there are `O(n + m)` loop iterations in total.

```python
from typing import List


def min_stamp_purchases(stamps: List[int], shop: List[int], target: int) -> int:
    stamps = sorted(stamps)
    shop = sorted(shop)
    n, m = len(stamps), len(shop)
    reach, bought = 0, 0
    i, j = 0, -1          # j = index of the largest kiosk value <= reach + 1

    while reach < target:
        if i < n and stamps[i] <= reach + 1:
            reach += stamps[i]
            i += 1
            continue

        while j + 1 < m and shop[j + 1] <= reach + 1:
            j += 1
        if j < 0:
            return -1     # nothing can ever pay the amount reach + 1

        d = shop[j]
        limit = target
        if i < n:
            limit = min(limit, stamps[i] - 1)
        if j + 1 < m:
            limit = min(limit, shop[j + 1] - 1)

        c = (limit - reach + d - 1) // d   # ceil; limit > reach always
        bought += c
        reach += c * d

    return bought
```

In fixed-width languages, keep `reach`, `limit` and `c * d` in 64-bit
integers. The drawer alone can total up to `10^14`.

Checked against all six self-check cases, and against a brute-force search over
every multiset of purchases with exact subset-sum testing on 3,000 random small
inputs. They all agree.

## Complexity

- **Time:** `O(n log n + m log m)` for sorting. The greedy loop is `O(n + m)`
  because of the batching.
- **Space:** `O(n + m)` for the sorted copies (`O(1)` extra if you sort in
  place).

## Follow-up sketch

With prices the exchange argument fails. A big stamp may cost much more than
several small ones, so "largest value" is no longer the best choice per unit of
cost. You still only care about the reach. A shortest-path or DP view works:
the state is the reach `r`, and the moves are "use the next free drawer stamp"
or "buy value `d <= r + 1` at cost `price[d]`". That is fine for a small
`target` (Dijkstra or DP over `0..target`). For a large `target`, batching the
purchases again takes real care, because the cheapest choice can change as the
reach grows.
