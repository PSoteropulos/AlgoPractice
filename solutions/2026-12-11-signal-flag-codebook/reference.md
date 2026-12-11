# Signal Flag Codebook — Reference Solution

## Approach

A one-to-one codebook is a pairing that must hold in **both** directions, so
keep two hash maps while scanning the paired positions left to right:

- `flag_to_word`: the word each flag has been read as so far.
- `word_to_flag`: the flag each word has been used for so far.

At position `i`, with flag `f = flags[i]` and word `w = words[i]`:

1. If `f` is already in `flag_to_word` and maps to a word other than `w`,
   the same flag now stands for two words. The notes break at `i`.
2. If `w` is already in `word_to_flag` and maps to a flag other than `f`,
   two different flags now share a word. The notes break at `i`.
3. Otherwise record `f -> w` and `w -> f` and continue.

Only the first `min(len(flags), len(words))` positions are pairs. If none of
them break, return `-1` when the lengths are equal, and otherwise the common
length, which is the index of the first unpaired entry. Checking the pairs
before the lengths is what makes a real break win over a length mismatch
(for example `"AAB"` with `["x", "y"]` returns `1`, not `2`).

The usual mistake is to check only one direction. With only
`flag_to_word`, Example 3 (`"ABC"`, `["red", "blue", "red"]`) looks fine,
because `C` is a new flag. The reverse map is what catches `"red"` being
claimed by a second flag.

```python
from typing import List


def first_break(flags: str, words: List[str]) -> int:
    flag_to_word = {}
    word_to_flag = {}
    n = min(len(flags), len(words))
    for i in range(n):
        f, w = flags[i], words[i]
        if flag_to_word.setdefault(f, w) != w:
            return i
        if word_to_flag.setdefault(w, f) != f:
            return i
    return -1 if len(flags) == len(words) else n
```

`setdefault` stores the pair the first time a key is seen and otherwise
returns the stored value, so one call both checks and records each side.
When the first check fails we return straight away, so the half-written
state never matters.

## Complexity

Let `n = min(len(flags), len(words))` and `L <= 20` the maximum word length.

- **Time:** `O(n * L)`. Each position does a constant number of hash-map
  operations, and hashing or comparing a word costs `O(L)`.
- **Space:** `O(k * L)`, where `k` is the number of distinct flags paired.
  `k <= 26`, because every entry in `word_to_flag` is matched by exactly one
  entry in `flag_to_word`. So the extra space is effectively constant.

## Verified against

All 8 self-check cases in the challenge stubs (3 examples, plus single pair,
more words than flags, more flags than words, break before a length
mismatch, two flags sharing one word). I also checked it against an
independent brute force, which tests every pair of pairs in each prefix for
`(flag_a == flag_b) == (word_a == word_b)`, on 30,000 random inputs. All
matched.

## Follow-up sketch

The two maps already work on a stream: each arriving pair is checked and
recorded in `O(L)` time, and the break is reported the moment it happens.
Memory is `O(distinct flags + distinct words)` entries, and the bijection
keeps those two counts equal, so here it is at most 26 of each. For
case-insensitive words, normalize each word (for example `w.lower()`, or
`casefold()` for full Unicode) before using it as a key. Store and compare
only the normalized form.
