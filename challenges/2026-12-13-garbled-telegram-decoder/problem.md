# Garbled Telegram Decoder

**Difficulty:** Hard
**Topic:** Tries (with Dynamic Programming)

## Description

A telegraph office receives a message `s` as one long run of lowercase
letters. The operator removed all the spaces. The office has a codebook,
`words`, that lists every word senders are allowed to use.

The line is noisy. The receiver knows how a message gets damaged:

- A word in the message may arrive **exactly**, or with **one** letter
  swapped for a different letter. The length never changes.
- A word never has two or more letters damaged.

To decode `s`, cut it into consecutive **pieces** that cover the whole string
with no gaps and no overlaps. Every piece must match some codebook word `w`:

- the piece has the same length as `w`, and
- the piece and `w` differ in **at most one** position.

A piece that equals a codebook word costs `0` corrections. A piece that differs
from its closest codebook word in exactly one position costs `1` correction.
If a piece equals one codebook word and is one letter away from another, it
costs `0`.

Return the **minimum total number of corrections** over all valid ways to cut
`s`. If `s` cannot be cut into valid pieces at all, return `-1`.

Codebook words can be used any number of times, in any order.

## Examples

### Example 1

**Input:** `s = "cqtdig"`, `words = ["cat", "dog"]`

**Output:** `2`

**Explanation:** The only possible cut is `"cqt" | "dig"`. `"cqt"` is
`"cat"` with one letter damaged (`a -> q`), and `"dig"` is `"dog"` with one
letter damaged (`o -> i`). That is 1 + 1 = 2 corrections.

### Example 2

**Input:** `s = "abzde"`, `words = ["abc", "de", "ab", "zde"]`

**Output:** `0`

**Explanation:** The cut `"abz" | "de"` works: `"abz"` is one letter away
from `"abc"` and `"de"` is exact, for a total of 1 correction. But the cut
`"ab" | "zde"` uses two exact codebook words, so it needs no corrections.
Taking the longest match first is not always best.

### Example 3

**Input:** `s = "hello"`, `words = ["help", "lo"]`

**Output:** `-1`

**Explanation:** The first piece must start at index 0. The only codebook
words that fit there are `"help"` (the piece `"hell"`, one correction) and
`"lo"` (the piece `"he"`, two letters differ, not allowed). After `"hell"`,
only `"o"` is left, and no codebook word has length 1. No valid cut exists.

## Constraints

- `1 <= s.length <= 10^4`
- `1 <= words.length <= 10^4`
- `1 <= words[i].length <= 20`
- `s` and every `words[i]` consist only of lowercase English letters.
- All strings in `words` are distinct.

## Follow-up

Checking every codebook word at every position of `s` costs about
`s.length * words.length * 20` steps, which is too slow at the upper limits.
A trie lets you walk all words that start at a given position together. How
do you walk the trie while allowing **at most one** mismatch, and how many
trie nodes can be active at once?

Further: what changes if each word may have up to `k` damaged letters
(and each damaged letter costs one correction)? Can you also return one
decoded message (the list of codebook words) that achieves the minimum?
