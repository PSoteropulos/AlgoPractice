# Rooftop Tank Pump Rate — Reference Solution

## Approach

**1. Rule out the impossible case.** Right after a refill the tank holds at
most `capacity` liters. If any `demand[i] > capacity`, no rate can work, so
return `-1`.

**2. Feasibility is monotone in `r`.** Let `L_r(i)` be the level after hour
`i`'s draw when pumping at rate `r`. One hour does
`L -> min(capacity, L + r) - d`. That never decreases when `L` goes up or
`r` goes up. By induction over the hours, `r' >= r` gives
`L_{r'}(i) >= L_r(i)` at every hour. So if `r` never runs dry, neither does
any larger rate. Spilling clips the level, but it can never make a higher
rate end up *below* a lower one.

**3. Bound the search.** Once step 1 passes, `r = max(demand)` always works.
After each refill the level is at least `min(capacity, r) >= max(demand)`.
(This is also the smallest bound that is always safe. With `initial = 0`
and a single hour, the answer is exactly `demand[0]`.) The answer is
therefore in `[0, max(demand)]`.

**4. Binary search on the answer.** For a candidate `r`, simulate the day in
`O(n)`, stopping at the first hour that runs dry. Find the smallest `r` that
passes.

A common trap is to ignore the spill and compute
`ceil((total demand - initial) / n)`, or a prefix-average formula. Example 2
shows why that's wrong. Water pumped during quiet hours overflows, so the
real answer (6) is double the uncapped one (3).

## Code (Python)

```python
from typing import List


def min_pump_rate(capacity: int, initial: int, demand: List[int]) -> int:
    if any(d > capacity for d in demand):
        return -1

    def never_runs_dry(r: int) -> bool:
        level = initial
        for d in demand:
            level = min(capacity, level + r)
            if level < d:
                return False
            level -= d
        return True

    lo, hi = 0, max(demand)  # hi always works after the check above
    while lo < hi:
        mid = (lo + hi) // 2
        if never_runs_dry(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo
```

## Complexity

- **Time:** `O(n log M)`, where `M = max(demand) <= 10^9`. That's about 30
  simulations of `O(n)` each.
- **Space:** `O(1)` beyond the input.

In 32-bit languages, keep `level + r` in a 64-bit integer. It can reach about
`2 * 10^9`.
