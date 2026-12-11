# Signal Flag Codebook

**Difficulty:** Easy
**Topic:** Hashing

## Description

A ship talks to the harbor by raising signal flags, one at a time. Each flag
is an uppercase letter, and the whole sequence it raised is the string
`flags`. A harbor clerk watches the flags and writes down the word each one
stands for, in order. The clerk's notes are the list `words`, so `words[i]`
is the clerk's reading of `flags[i]`.

The clerk does not have the codebook. The notes are only believable if some
codebook could have produced them. A codebook pairs flags and words
**one-to-one**:

- the same flag always stands for the same word, and
- two different flags never stand for the same word.

Position `i` pairs `flags[i]` with `words[i]`. Read the pairs from left to
right. The notes **break** at position `i` if pairs `0` through `i` cannot
all come from one codebook, while pairs `0` through `i - 1` still can.

Return the index of the first position where the notes break.

If no position breaks, compare the lengths:

- If `flags` and `words` have the same length, the notes are fully
  consistent. Return `-1`.
- Otherwise, one side has an entry with no partner. Return
  `min(len(flags), len(words))`, which is the index of the first unpaired
  entry.

A break inside the paired part is always reported first, even if the
lengths also differ.

Words are compared exactly. They are all lowercase, so `"sail"` and
`"sail"` match and `"sail"` and `"sails"` do not.

## Examples

### Example 1

**Input:** `flags = "ABAC"`, `words = ["sail", "port", "sail", "dock"]`

**Output:** `-1`

**Explanation:** The codebook `A -> sail`, `B -> port`, `C -> dock` explains
every pair. Flag `A` appears twice and is read as `"sail"` both times. The
lengths are equal, so the notes are fully consistent.

### Example 2

**Input:** `flags = "ABBA"`, `words = ["north", "south", "south", "west"]`

**Output:** `3`

**Explanation:** Pairs 0 to 2 fit `A -> north`, `B -> south`. At position 3,
flag `A` is read as `"west"`, but `A` already stands for `"north"`. The same
flag cannot stand for two words, so the notes break at index 3.

### Example 3

**Input:** `flags = "ABC"`, `words = ["red", "blue", "red"]`

**Output:** `2`

**Explanation:** Flag `C` has not been seen before, so on its own it could
stand for anything. But `"red"` already belongs to flag `A`, and two
different flags cannot share a word. The notes break at index 2.

## Constraints

- `1 <= flags.length <= 10^4`
- `1 <= words.length <= 10^4`
- `flags` consists only of uppercase English letters `'A'` to `'Z'`.
- `1 <= words[i].length <= 20`
- `words[i]` consists only of lowercase English letters.

## Follow-up

The flags now arrive one at a time over a radio link, together with the
clerk's reading of each one. You must report a break the moment it happens,
without storing the whole history. How much memory does your approach need,
in terms of the number of **distinct** flags and words seen? What changes if
the clerk's handwriting is unreliable about capital letters, so that words
should be compared case-insensitively?
