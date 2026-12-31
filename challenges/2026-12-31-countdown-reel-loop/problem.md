# Countdown Reel Loop

**Difficulty:** Easy
**Topic:** Linked Lists (also: Two Pointers)

## Description

A New Year's Eve broadcast plays a reel of video clips. The reel is a singly
linked list: `head` is the first clip, each node's `val` is that clip's length
in seconds, and `next` points to the clip that plays right after it.

The reel ends in one of two ways:

- The last clip's `next` is `null`, so the broadcast stops after it.
- The last clip's `next` points back to some clip already in the reel
  (possibly itself). From then on, the same group of clips repeats forever.
  This group is the **loop**.

Return the length in seconds of **one full pass through the loop**, which is
the sum of `val` over every clip in the loop, each counted once. If the reel
has no loop, return `0`.

Different clips can have the same length, so equal values do **not** mean you
have reached the same clip again.

You must not modify the list.

## Examples

In the examples, `loopTo` is the 0-based position of the clip that the last
clip's `next` points to, or `-1` if it is `null`. It only describes how the
list is built and is **not** passed to your function.

### Example 1

**Input:** `head = [5, 3, 8, 2]`, `loopTo = 1`

**Output:** `13`

**Explanation:** The clips play as `5, 3, 8, 2, 3, 8, 2, 3, ...`. The loop is
the clips `3, 8, 2`, so one pass takes `3 + 8 + 2 = 13` seconds. The opening
clip of `5` seconds plays only once and is not part of the loop.

### Example 2

**Input:** `head = [4, 6, 1]`, `loopTo = -1`

**Output:** `0`

**Explanation:** The broadcast stops after the third clip, so there is no loop.

### Example 3

**Input:** `head = [7, 7, 7, 7, 7]`, `loopTo = 3`

**Output:** `14`

**Explanation:** Only the last two clips repeat, so one pass takes
`7 + 7 = 14` seconds. All five clips have the same length, so comparing values
instead of nodes gives a wrong answer here.

## Constraints

- The number of clips is in the range `[0, 10^5]`. An empty reel has no loop.
- `1 <= Node.val <= 10^4`
- `loopTo` is `-1` or a valid position in the list.

## Follow-up

1. Remembering every clip you have visited takes `O(n)` extra space. Can you
   solve it with `O(1)` extra space?
2. How many seconds of video play **before** the loop's first clip starts for
   the first time? Can you find that in `O(1)` extra space too?
