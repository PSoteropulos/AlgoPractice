# Clock Tower Chimes — Reference Solution

## Approach

Let `count(x)` be the number of chime moments in seconds `1..x`. It never
decreases as `x` grows, so the answer is the **smallest `x` with
`count(x) >= k`**. Find it with a binary search on `x`.

**Bounds.** The bell with the smallest period, `p_min`, rings `k` times by
second `p_min * k` (at most `10^18`). So the answer lies in `[1, p_min * k]`.

**Counting with inclusion-exclusion.** The seconds in `1..x` where bell `i`
rings number `x // p_i`. Adding these up counts a second shared by several
bells more than once. A second is a multiple of every bell in a set `S`
exactly when it is a multiple of `lcm(S)`. Inclusion-exclusion gives

```
count(x) = sum over non-empty subsets S of (-1)^(|S|+1) * (x // lcm(S))
```

With `m <= 12` bells there are at most `4095` subsets.

**Overflow and pruning.**

1. **Clean the input first.** Drop duplicate periods. Also drop any period
   that is a multiple of another period: those seconds are already chime
   moments of the smaller bell. This leaves the same set of chime moments
   and often removes many subsets.
2. **Cap the LCMs.** Precompute `(lcm(S), sign)` once with a DFS that grows
   each subset one bell at a time. If `lcm(S)` would be larger than the
   upper bound `hi = p_min * k`, then `x // lcm(S) = 0` for every `x` we
   query. The same holds for every superset of `S`, since adding bells only
   grows the LCM. So skip `S` and its whole branch. In a fixed-width
   language, test `l / g > hi / p` before computing `l / g * p` so the
   multiplication never overflows.

Each step of the binary search then sums over the precomputed terms.

## Python

```python
from math import gcd
from typing import List


def kth_chime_moment(periods: List[int], k: int) -> int:
    ps = sorted(set(periods))
    # Drop periods that are multiples of a smaller period (they add nothing).
    base = [p for p in ps if not any(q != p and p % q == 0 for q in ps)]

    hi = base[0] * k          # the smallest-period bell alone reaches k by here
    terms = []                # (lcm of subset, +1 / -1)

    def dfs(start: int, cur_lcm: int, sign: int) -> None:
        for j in range(start, len(base)):
            p = base[j]
            reduced = cur_lcm // gcd(cur_lcm, p)
            if reduced > hi // p:          # lcm would exceed hi: contributes 0,
                continue                   # and so does every superset
            new_lcm = reduced * p
            terms.append((new_lcm, sign))
            dfs(j + 1, new_lcm, -sign)

    dfs(0, 1, 1)

    def count(x: int) -> int:
        return sum(sign * (x // l) for l, sign in terms)

    lo = 1
    while lo < hi:
        mid = (lo + hi) // 2
        if count(mid) >= k:
            hi = mid
        else:
            lo = mid + 1
    return lo
```

## Complexity

Let `m = periods.length` and `T` be the number of subsets that survive
pruning (`T <= 2^m - 1 = 4095`).

- **Time:** `O(m^2 + T log P + T * log(p_min * k))`. Here `P` is the size
  of the largest period: the `log P` factor is the `gcd` work while
  building the terms. The binary search takes about 60 steps, and each one
  costs `O(T)`.
- **Space:** `O(T + m)` for the list of terms and the recursion stack.

## Why the binary search returns a chime moment

`count(x) - count(x - 1)` is `1` when `x` is a chime moment and `0`
otherwise. So the smallest `x` with `count(x) >= k` is the second where the
count first reaches `k`. That is exactly the second of the `k`-th chime
moment.

## Verification

The function passes every case in the challenge's self-check (the three
examples plus four edge cases). One edge case uses twelve primes near
`10^9`, whose subset LCMs overflow 64 bits. The function was also checked
against two independent methods:

- a version with no pruning, using Python's exact big integers to compute
  every subset LCM;
- a brute-force scan that counts one second at a time, run on 3,000 random
  small inputs.

All results matched.
