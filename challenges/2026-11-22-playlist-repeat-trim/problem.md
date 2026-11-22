# Playlist Repeat Trim

**Difficulty:** Medium
**Topic:** Two Pointers / Sliding Window (Minimum Covering Window)

## Description

A radio host has built a playlist for tonight's show. The playlist is given as
an integer array `songs`, where `songs[i]` is the ID of the artist who
performs the `i`-th song. The station has a rule: during a single show, **no
artist may be played more than `cap` times**.

The playlist is already approved for timing, so the host is only allowed to
make one kind of edit: cut out **exactly one contiguous block** of songs
`songs[i..j]` (the block may be empty, meaning nothing is cut). The songs
before and after the block are then played in their original order.

Return the **minimum length** of the block that must be cut so that, in the
remaining playlist, every artist appears at most `cap` times.

Cutting the entire playlist always satisfies the rule, so an answer always
exists.

## Examples

**Example 1**

```
Input:  songs = [4,2,4,3,4,2], cap = 1
Output: 3
```
Explanation: Artist 4 appears 3 times and artist 2 appears twice, so the cut
must remove at least two 4s and at least one 2. The block `songs[0..2] =
[4,2,4]` does exactly that, leaving `[3,4,2]`, in which every artist appears
once. No block of length 2 contains two 4s and a 2.

**Example 2**

```
Input:  songs = [1,2,3,1,2], cap = 2
Output: 0
```
Explanation: No artist appears more than twice, so nothing needs to be cut.

**Example 3**

```
Input:  songs = [2,1,2,3,1,2,1], cap = 1
Output: 5
```
Explanation: Artists 1 and 2 each appear 3 times, so the cut must contain at
least two 1s and at least two 2s. Every block of length 4 fails (for example
`[2,1,2,3]` has only one 1, and `[1,2,3,1]` has only one 2), but
`songs[0..4] = [2,1,2,3,1]` works and leaves `[2,1]`.

## Constraints

- `1 <= songs.length <= 10^5`
- `1 <= songs[i] <= 10^9`
- `1 <= cap <= songs.length`

## Follow-up

Trying every block is `O(n^2)` blocks (or worse if you recount each one). Can
you solve it in `O(n)` time with a single left-to-right sweep, using `O(k)`
extra space where `k` is the number of distinct artists?
