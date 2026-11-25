# Misprinted Serial Pairs

**Difficulty:** Medium
**Topic:** Hashing (Wildcard Keys / Counting Pairs)

## Description

A factory stamps a serial code onto every part it makes. All codes in a batch
have the **same length** `L`, and each character is a lowercase letter or a
digit.

The stamping machine sometimes misprints exactly one character. To find
likely misprints, quality control wants to know how many pairs of codes are
**one-off**. Two codes are one-off when they differ in **exactly one**
position. They must match at the other `L - 1` positions.

Two identical codes are **not** one-off (they differ in zero positions).
Codes that differ in two or more positions are not one-off either.

Given the array `codes`, return the number of index pairs `(i, j)` with
`i < j` such that `codes[i]` and `codes[j]` are one-off. The same code may
appear more than once in `codes`. Each copy is a separate index, so each
copy is counted in its own pairs.

## Examples

**Example 1**

```
Input:  codes = ["abc", "abd", "xbc", "abc"]
Output: 4
```
Explanation: Check all six index pairs:
- `(0,1)` `"abc"` / `"abd"`: differ only at position 2. **One-off.**
- `(0,2)` `"abc"` / `"xbc"`: differ only at position 0. **One-off.**
- `(0,3)` `"abc"` / `"abc"`: identical, so not one-off.
- `(1,2)` `"abd"` / `"xbc"`: differ at positions 0 and 2, so not one-off.
- `(1,3)` `"abd"` / `"abc"`: differ only at position 2. **One-off.**
- `(2,3)` `"xbc"` / `"abc"`: differ only at position 0. **One-off.**

**Example 2**

```
Input:  codes = ["k9", "k9", "k9"]
Output: 0
```
Explanation: Every pair is identical, and identical codes are never one-off.

**Example 3**

```
Input:  codes = ["aaaa", "aaab", "aaba", "abaa", "baaa", "bbbb"]
Output: 4
```
Explanation: `"aaaa"` is one-off from each of the next four codes. Any two
of those four differ in two positions (for example, `"aaab"` and `"aaba"`
differ at positions 2 and 3). `"bbbb"` differs from every other code in at
least three positions.

## Constraints

- `1 <= codes.length <= 2 * 10^4`
- `1 <= L <= 20`, where `L` is the length of every code
- All codes have the same length `L`.
- Each character of each code is a lowercase English letter or a digit.
- Return the answer as a 64-bit integer.

## Follow-up

Comparing every pair is O(n² · L), which is too slow at the upper limits.
Can you get O(n · L²) by hashing, or O(n · L) with a polynomial rolling hash?
For O(n · L), think about how to update a code's hash in O(1) when one
character is replaced by a wildcard.
