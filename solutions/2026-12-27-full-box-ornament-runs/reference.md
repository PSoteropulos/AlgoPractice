# Full-Box Ornament Runs — Reference Solution

## Approach

A run is clean exactly when **every design appears in it a multiple of `k`
times**.

**From runs to prefixes.** For each prefix of the row, record its *state*: the
count of every design, taken modulo `k`. The run between two prefixes adds a
multiple of `k` to every count exactly when the two prefixes have the **same
state**. So the answer is the number of pairs of prefixes with equal states,
including the empty prefix. While scanning, a hash map from state to "times
seen so far" counts those pairs.

**The hard part.** A state is a table with up to `n` entries. Building or
comparing it at every position costs `O(n)` each time, which is `O(n^2)` in
total. The state has to be squeezed into one number that is cheap to update.

**Fingerprint.** Give each design `v` its own random number `r[v]`, and let

```
fingerprint = sum over v of (count[v] mod k) * r[v]    (mod P)
```

with the prime `P = 2^61 - 1`. Adding one ornament of design `v` changes only
one term:

- normally the count goes up by one, so add `r[v]`;
- when the count reaches `k` it wraps to `0`, so the change is
  `-(k - 1) * r[v]`.

Equal states always give equal fingerprints. Two different states differ in
some design by a nonzero amount smaller than `P`, so for random `r` they
collide with probability about `1 / P`. With at most about `2 * 10^10` pairs of
prefixes, the chance of any collision in a whole input is below `10^-7`.

**Common mistakes.**

- Using the design number itself instead of a random number. For example, with
  `k = 2` the XOR of `[1, 2, 3]` is `0`, although nothing pairs up.
- Forgetting the empty prefix, which loses every clean run that starts at
  position `0`.
- Storing the answer in a 32-bit integer.

## Code (Python)

```python
import random
from typing import List


def count_clean_runs(designs: List[int], k: int) -> int:
    P = (1 << 61) - 1
    rand = {}    # design -> its random number
    count = {}   # design -> how many seen so far, modulo k

    fingerprint = 0
    seen = {0: 1}  # the empty prefix
    total = 0

    for v in designs:
        if v not in rand:
            rand[v] = random.randrange(P)
            count[v] = 0

        if count[v] + 1 == k:
            fingerprint = (fingerprint - (k - 1) * rand[v]) % P
            count[v] = 0
        else:
            fingerprint = (fingerprint + rand[v]) % P
            count[v] += 1

        earlier = seen.get(fingerprint, 0)
        total += earlier
        seen[fingerprint] = earlier + 1

    return total
```

**Other languages.** In C#, Java and Go, let 64-bit arithmetic overflow
naturally instead of reducing modulo `P`; the collision chance rises to at most
about `k / 2^64` per pair, which is still negligible. In TypeScript, use
`BigInt` with `BigInt.asUintN(64, ...)`.

## Walkthrough (Example 2)

`designs = [1, 2, 1, 2, 2, 1, 1]`, `k = 3`. States are written as (count of
`1` mod 3, count of `2` mod 3).

| Ornaments taken | State    | Earlier prefixes with this state |
|-----------------|----------|----------------------------------|
| 0               | `(0, 0)` | -                                |
| 1               | `(1, 0)` | 0                                |
| 2               | `(1, 1)` | 0                                |
| 3               | `(2, 1)` | 0                                |
| 4               | `(2, 2)` | 0                                |
| 5               | `(2, 0)` | 0                                |
| 6               | `(0, 0)` | 1 (run `0..5`)                   |
| 7               | `(1, 0)` | 1 (run `1..6`)                   |

The total is `2`.

## Complexity

- **Time:** `O(n)` expected. Each ornament needs a constant number of hash map
  operations.
- **Space:** `O(n)` for the maps.

## Follow-up notes

1. *Deterministic version.* Number the distinct designs and build a segment
   tree whose leaves hold the counts modulo `k`. Give every node an integer ID
   that depends only on its contents: a leaf's ID is its count, and an inner
   node's ID is looked up in a map keyed by `(level, left ID, right ID)`, with
   a new ID handed out for each unseen key. Two states are equal exactly when
   their root IDs are equal. One ornament changes one leaf and its `O(log n)`
   ancestors, so the total is `O(n log n)` expected time and space with no
   chance of a wrong answer.
2. *One ornament left over.* Besides equal states, also count earlier prefixes
   whose state differs from the current one by exactly one ornament of a
   design `v`. For each of the at most `20` designs, compute the fingerprint of
   the current state with one `v` taken back: subtract `r[v]`, or add
   `(k - 1) * r[v]` if the count of `v` is `0`. Then look it up in the same
   map. This takes `O(20 * n)` time. When `k = 1` nothing can ever be left
   over, so skip this step.

## Verification

This code passes all seven self-check cases in the challenge stubs, including
the two with 200,000 ornaments. It also matched a brute-force checker on 6,000
random rows of up to 16 ornaments, as did an implementation of each follow-up
idea.
