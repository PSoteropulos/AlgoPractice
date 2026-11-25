# Misprinted Serial Pairs — Reference Solution

## Approach

Checking every pair of codes costs O(n² · L). That is about 4 · 10⁹ character
comparisons at the limits, which is too slow. Instead, use **wildcard keys**.

For each position `p`, replace the character at `p` with a wildcard `*`.
For example, at `p = 1` the code `"abc"` becomes `"a*c"`. Two codes get the
same key at position `p` exactly when they match everywhere **except
possibly** at `p`. So for each position, group the codes by their wildcard
key. A group of size `k` gives `k·(k-1)/2` pairs.

Add these pair counts over all `L` positions. Then look at how often each
kind of pair was counted:

- A **one-off** pair differs at exactly one position `p`. It shares a key
  only at position `p`, so it is counted **once**.
- An **identical** pair shares a key at **every** position, so it is counted
  **`L` times**. We do not want these pairs.
- A pair that differs in **two or more** positions never shares a key, so it
  is counted **zero** times.

So the answer is:

```
answer = (sum over positions of the wildcard-key pair counts)
         - L * (number of identical pairs)
```

Count the identical pairs the same way, by grouping the unmodified codes.

```python
from collections import Counter
from typing import Iterable, List


def _pairs(keys: Iterable[str]) -> int:
    """Number of index pairs that share a key."""
    return sum(k * (k - 1) // 2 for k in Counter(keys).values())


def count_one_off_pairs(codes: List[str]) -> int:
    length = len(codes[0])
    total = 0
    for p in range(length):
        total += _pairs(code[:p] + "*" + code[p + 1:] for code in codes)
    return total - length * _pairs(codes)
```

The `*` can never clash with a real character, because codes only contain
lowercase letters and digits.

Checked against every self-check case in `solution.py` (all six pass). It was
also checked against an O(n² · L) brute force on 3,000 random small batches.

## Complexity

- **Time:** O(n · L²). There are `L` positions. For each one we build `n`
  keys of length `L` and hash them.
- **Space:** O(n · L) for one position's keys and hash map at a time.

## Follow-up: O(n · L) with rolling hashes

Compute a polynomial hash `H = Σ code[i] · B^(L-1-i)` (mod a large prime) for
each code once. Replacing character `i` with a wildcard value `w` then gives
`H - (code[i] - w) · B^(L-1-i)`, which takes O(1). Use these integer keys
instead of building strings. To avoid hash collisions, use two moduli or
store `(position, hash)` pairs in a 64-bit key.
