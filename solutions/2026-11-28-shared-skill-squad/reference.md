# Reference: Shared Skill Squad

## Approach

Build the answer **one bit at a time, from the highest bit down**, and decide
each bit greedily.

Bit `b` is worth `2^b`, which is more than all lower bits put together
(`2^b > 2^(b-1) + ... + 2^0`). So if some squad can keep bit `b` together with
the higher bits already chosen, the best answer must keep it, whatever happens
to the lower bits. That makes the greedy choice safe.

Keep `ans`, the bits fixed so far. For each bit `b` from 29 down to 0
(`10^9 < 2^30`), try `candidate = ans | (1 << b)`. A squad's AND contains every
bit of `candidate` exactly when every robot in it has all of those bits, that
is, when `skills[i] & candidate == candidate` for each of them. So such a squad
exists if and only if **at least `k` robots** pass that test. If they do, keep
the bit (`ans = candidate`). Otherwise drop it and move on.

At the end, any `k` of the robots that pass the test for `ans` form a squad
whose AND is exactly `ans`. Its AND contains `ans`, and it cannot have an extra
bit: the greedy step dropped every other bit because fewer than `k` robots
could also have it.

Watch for this trap: "pick the `k` largest masks" is wrong. In Example 3,
`[8, 7, 7, 1]` with `k = 2`, the largest pair `{8, 7}` has AND `0`, but `{7, 7}`
gives `7`.

```python
from typing import List


def max_shared_mask(skills: List[int], k: int) -> int:
    ans = 0
    for b in range(29, -1, -1):
        candidate = ans | (1 << b)
        holders = sum(1 for x in skills if x & candidate == candidate)
        if holders >= k:
            ans = candidate
    return ans
```

## Complexity

- **Time:** `O(n * B)`, where `B = 30` is the number of bits, so about
  `3 * 10^6` simple operations at the limits.
- **Space:** `O(1)` extra.

## Follow-up sketch

Let `m` be the number of robots with `skills[i] & ans == ans`. Each squad of
`k` of those robots has AND exactly `ans`, by the argument above. Any squad
with a robot outside that group has an AND missing a bit of `ans`. So the
count is `C(m, k) mod (10^9 + 7)`. Compute it with factorials and modular
inverses.
