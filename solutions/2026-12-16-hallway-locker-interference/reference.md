# Hallway Locker Interference — Reference Solution

## Approach

**Count each bit separately over a sliding window of the last `k` lockers.**

XOR works one bit at a time. Bit `b` of `x XOR y` is `1` exactly when `x` and
`y` differ at bit `b`, and then it adds `2^b` to the value. So the total
interference is:

```
sum over bits b of  2^b * (number of in-range pairs that differ at bit b)
```

Now walk the row from left to right and treat each locker `j` as the
**right** end of its pairs. Its partners are the lockers in the window
`[max(0, j - k), j - 1]`, which holds `size = min(j, k)` lockers. For each bit
`b`, keep `ones[b]`, the number of lockers in that window with bit `b` set.
Then the number of partners that differ from `codes[j]` at bit `b` is:

- `size - ones[b]` if `codes[j]` has bit `b` set (partners with a `0` there),
- `ones[b]` otherwise (partners with a `1` there).

Add `differ * 2^b` to the total for every bit. Then slide the window. Locker
`j` joins it, and locker `j - k` leaves it before locker `j + 1` is
processed, because `(j + 1) - (j - k) = k + 1 > k`. In the code, the
leaving locker is removed at the start of step `j`, which is the same thing:
it is `codes[j - k - 1]`.

Every pair `(i, j)` with `j - i <= k` is counted exactly once, at its right
end `j`, so the sum is exact.

**Keeping numbers small.** One term is at most `10^5 * 2^29`, about
`5.4 * 10^13`. That is below `2^53`, so it is exact even in JavaScript. Take
the modulo after each addition, and the running total always stays below
`10^9 + 7` between additions. Without the modulo, the total for the largest inputs is
about `2.7 * 10^18`. That fits in a signed 64-bit integer but not in a
JavaScript number.

```python
from typing import List

MOD = 1_000_000_007
BITS = 30


def total_interference(codes: List[int], k: int) -> int:
    ones = [0] * BITS          # ones[b]: lockers in the window with bit b set
    total = 0
    for j, code in enumerate(codes):
        # Locker j - k - 1 is now more than k positions back: drop it.
        if j - k - 1 >= 0:
            leaving = codes[j - k - 1]
            for b in range(BITS):
                ones[b] -= (leaving >> b) & 1

        size = min(j, k)       # partners of j: lockers j-size .. j-1
        for b in range(BITS):
            if (code >> b) & 1:
                differ = size - ones[b]
            else:
                differ = ones[b]
            total = (total + differ * (1 << b)) % MOD

        # Locker j becomes a partner for the lockers after it.
        for b in range(BITS):
            ones[b] += (code >> b) & 1
    return total
```

## Walkthrough (Example 1)

`codes = [4, 7, 1, 4]` (binary `100, 111, 001, 100`), `k = 2`.

| j | code | window       | ones (b2 b1 b0) | differ (b2 b1 b0) | added |
|---|------|--------------|-----------------|-------------------|-------|
| 0 | 100  | (empty)      | 0 0 0           | 0 0 0             | 0     |
| 1 | 111  | [100]        | 1 0 0           | 0 1 1             | 3     |
| 2 | 001  | [100, 111]   | 2 1 1           | 2 1 1             | 11    |
| 3 | 100  | [111, 001]   | 1 1 2           | 1 1 2             | 8     |

At `j = 2`, the `differ` row gives `2*4 + 1*2 + 1*1 = 11`, which matches
`5 + 6` from the pairs `(0, 2)` and `(1, 2)`. At `j = 3`, locker `0` has
left the window. Total: `0 + 3 + 11 + 8 = 22`.

## Complexity

- **Time:** `O(n * B)` with `B = 30`. Each locker does three loops over the
  bits.
- **Space:** `O(B)` for the `ones` counters.

## Common pitfalls

- **Off-by-one on the window.** Pairs at distance exactly `k` count. The
  window for `j` is `j - k .. j - 1`, so the locker to drop at step `j` is
  `j - k - 1`, not `j - k`.
- **`k > n - 1`.** `size = min(j, k)` handles it. No locker is ever
  dropped, and the answer is the sum over all pairs.
- **Overflow.** In Java, C# and Go, use 64-bit arithmetic for
  `differ * 2^b` (for example `1L << b` in Java and C#). In TypeScript, use
  `2 ** b` or `1 << b` (safe for `b <= 29`), and reduce modulo after every
  addition.
