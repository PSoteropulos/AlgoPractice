# Boardwalk Floodlight Budget — Reference Solution

## Approach

**1. Define the prefix DP.** Let `f[x]` be the minimum cost of a set of
floodlights that lights stalls `0..x-1`. Other stalls may be lit too. Set
`f[0] = 0`. The answer is `f[n]`, or `-1` if it is infinite.

**2. Recurrence.** Take an optimal set for `f[x]` and look at any floodlight
`j = [s, e, c]` in it that lights stall `x - 1` (some light must). Light `j`
covers nothing left of `s`, so the rest of the set already lights stalls
`0..s-1` and costs at least `f[s]`. In the other direction, any plan for
`f[s]` plus light `j` lights `0..x-1`. So:

```
f[x] = min over lights [s, e, c] with s <= x-1 <= e  of  f[s] + c
```

The base case and recurrence are correct even though lights overlap. The DP
never asks *which* stalls are lit twice, only how far the lit prefix reaches.
This is why example 3's overlapping plan `[0,2] + [1,3]` is found: it is
`f[1] + 3` where `f[1] = 3` comes from `[0,2]`.

**3. Make each step fast with a heap.** Done directly, the recurrence scans
every light for every `x`, which is `O(n * m)`. Instead, sweep `x` from `1`
to `n` and keep the lights that cover stall `x - 1` in a min-heap keyed by
`f[s] + c`:

- When the sweep reaches stall `s`, `f[s]` is already final. Push every
  light that starts at `s` with key `f[s] + c` and expiry `e`.
- Lazily pop the heap top while its expiry `e` is less than the current
  stall. Those lights no longer reach it.
- The heap top is `f[x]`. If the heap is empty, nothing lights stall `x - 1`,
  so return `-1`.

Each light is pushed and popped at most once.

A common trap is greedy "extend as far as possible" (the unweighted
interval-cover strategy). Example 1 shows why it fails: the two-light plan is
`10`, but the three-light plan is `7`.

## Code (Python)

```python
import heapq
from typing import List


def min_lighting_cost(n: int, lights: List[List[int]]) -> int:
    # Group floodlights by the stall where they start.
    starts_at = [[] for _ in range(n)]
    for s, e, c in lights:
        starts_at[s].append((e, c))

    # f[x] = min cost to light stalls 0..x-1 (f[0] = 0).
    f = [0] * (n + 1)
    active = []  # heap of (f[start] + cost, end)

    for x in range(1, n + 1):
        stall = x - 1
        # Floodlights starting at this stall become usable; f[stall] is final.
        for e, c in starts_at[stall]:
            heapq.heappush(active, (f[stall] + c, e))
        # Drop floodlights that no longer reach this stall.
        while active and active[0][1] < stall:
            heapq.heappop(active)
        if not active:
            return -1
        f[x] = active[0][0]
    return f[n]
```

Every `f[stall]` used above is finite. If any earlier stall had no light, the
loop would already have returned `-1`.

## Complexity

- **Time:** `O((n + m) log m)`, where `m = len(lights)`. Each light is pushed
  and popped at most once.
- **Space:** `O(n + m)` for the buckets, the `f` array and the heap.

In 32-bit languages, keep `f` and the heap keys in 64-bit integers. The
answer can reach `10^14`.

## Alternative: shortest path

Make nodes `0..n`, where node `x` means "stalls `0..x-1` are lit". Add an
edge `s -> e + 1` with weight `c` for each light, and an edge `x -> x - 1`
with weight `0` for every `x`, because a plan that lights a longer prefix
also lights a shorter one. The answer is the Dijkstra distance from node `0`
to node `n`. The complexity is the same.
