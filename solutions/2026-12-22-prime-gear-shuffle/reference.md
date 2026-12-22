# Prime Gear Shuffle — Reference Solution

## Approach

**Treat each prime on its own, and count gears.**

A move carries one prime from one box to another, so the total number of
gears of each prime never changes. Moves of different primes do not affect
each other either.

**Largest harmony.** Let `total[p]` be the number of `p`-gears across all
boxes. For `p^e` to divide the GCD, every one of the `n` boxes needs at least
`e` gears of `p`, so `n * e <= total[p]`. The best exponent is therefore
`share[p] = total[p] // n`, and we can reach it for every prime at once. The
largest harmony is the product of `p ^ share[p]` over all primes.

**Fewest moves.** The GCD determines its prime factorization, so reaching the
largest harmony means that every box holds at least `share[p]` gears of each
prime `p`. If box `i` holds `have` of them, it is short by
`max(0, share[p] - have)`.

- *Lower bound:* one move delivers one gear to one box, so it can reduce the
  total shortage by at most 1.
- *Achievable:* since `total[p] >= n * share[p]`, whenever some box is short,
  another box has more than `share[p]`. Take the gear from there, and no new
  shortage appears.

So the fewest moves is exactly the total shortage.

**Counting shortages quickly.** Checking every prime against every box is too
slow. Instead, start from the full demand `n * share[p]` and subtract what is
already in place: `min(have, share[p])` for each box that contains `p`. Boxes
without `p` subtract nothing, so they never need to be visited.

**Factorizing quickly.** Build a smallest-prime-factor (SPF) sieve up to
`max(ratios)`. Repeatedly dividing by `spf[x]` then factors any `x` in
`O(log x)` steps.

## Code (Python)

```python
from collections import defaultdict
from typing import List


def prime_gear_shuffle(ratios: List[int]) -> List[int]:
    n = len(ratios)
    top = max(ratios)

    # spf[x] = smallest prime factor of x
    spf = list(range(top + 1))
    p = 2
    while p * p <= top:
        if spf[p] == p:
            for multiple in range(p * p, top + 1, p):
                if spf[multiple] == multiple:
                    spf[multiple] = p
        p += 1

    # counts[p] = how many p-gears each box holds (only boxes that have any)
    counts = defaultdict(list)
    for x in ratios:
        while x > 1:
            p = spf[x]
            have = 0
            while x % p == 0:
                x //= p
                have += 1
            counts[p].append(have)

    harmony = 1
    moves = 0
    for p, held in counts.items():
        share = sum(held) // n
        if share == 0:
            continue
        harmony *= p ** share
        moves += n * share - sum(min(have, share) for have in held)
    return [harmony, moves]
```

## Complexity

Let `M = max(ratios)`.

- **Time:** `O(M log log M + n log M)`: the sieve, then at most `log2(M)`
  divisions per box.
- **Space:** `O(M + n log M)` for the sieve and the per-box counts. (A number
  up to `10^6` has at most 7 distinct primes, so the counts stay small.)

The harmony fits in 32 bits because the GCD is at most the smallest ratio,
which is at most the geometric mean of the ratios. Moves never change the
product of all ratios, so that mean stays at or below `10^6`.

## Follow-up notes

1. *Free discards.* Neither answer changes. Discarding never gives a box a
   gear it lacks, so the shortage argument still holds, and extra gears never
   hurt the GCD in the first place.
2. *At most `m` moves.* Now the primes compete for a shared budget. Raising
   the exponent of `p` to `e` has a cost (its total shortage at level `e`)
   and a value (`e * log p`), and you choose one level per prime. That is a
   grouped knapsack, so choosing greedily per prime can fail.
