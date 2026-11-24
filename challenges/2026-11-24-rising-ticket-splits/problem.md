# Rising Ticket Splits

**Difficulty:** Easy
**Topic:** Backtracking (String Partitioning / Pruned DFS)

## Description

A raffle booth prints each ticket as one long string of digits `s`. A ticket
is a **rising ticket** if you can cut `s` into **two or more** contiguous
pieces so that, read as whole numbers, the pieces are **strictly increasing**
from left to right.

Every piece must be a valid number:

- A piece may not have a leading zero. The single-digit piece `"0"` is
  allowed, but pieces such as `"05"` or `"00"` are not.
- Every character of `s` belongs to exactly one piece, and the pieces appear
  in their original order (you cut the string; you never rearrange it).

Return **every** way to cut `s` into a strictly increasing sequence of two or
more pieces. Each way is a list of the pieces as strings.

**Required output order:** compare two ways by the **lengths** of their
pieces, left to right. The way whose first piece is shorter comes first; if
the first pieces have the same length, the way with the shorter second piece
comes first, and so on. (Since both ways spell the same string `s`, equal
lengths so far means equal pieces so far, so this order is well defined.)
If no valid way exists, return an empty list.

## Examples

**Example 1**

```
Input:  s = "1234"
Output: [["1","2","3","4"],["1","2","34"],["1","234"],["12","34"]]
```
Explanation: The pieces must strictly increase, so:
- `1 < 2 < 3 < 4`, `1 < 2 < 34`, `1 < 234`, and `12 < 34` all work.
- `["1","23","4"]`, `["12","3","4"]`, and `["123","4"]` fail because a piece
  is not larger than the one before it.
- Ordering by piece lengths: `[1,1,1,1]`, `[1,1,2]`, `[1,3]`, `[2,2]`.

**Example 2**

```
Input:  s = "10203"
Output: [["10","203"]]
```
Explanation:
- Starting with `"1"`: the next piece would start with `0`, so it can only be
  `"0"`, and `0` is not greater than `1`.
- Starting with `"10"`: `"2"` and `"20"` are too small (`20` leaves `"3"`,
  which is smaller), but `"203"` works, giving `10 < 203`.
- Starting with `"102"` leaves `"03"`, whose only legal first piece `"0"` is
  too small. `"1020"` followed by `"3"` is decreasing.

**Example 3**

```
Input:  s = "11111"
Output: [["1","1111"],["11","111"]]
```
Explanation: Equal neighbours are not allowed (`1` then `1` fails, and so does
`11` then `11`), so a ticket made of one repeated digit can only rise by
making each piece longer than the previous. `["1","11","11"]` fails at the
last step.

## Constraints

- `1 <= s.length <= 15`
- `s` consists only of the digits `'0'`–`'9'`.
- Every piece fits in a signed 64-bit integer (and below `2^53`), so it is
  safe to convert pieces to numbers.

## Follow-up

Instead of converting pieces to integers, compare them directly as strings.
Without leading zeros, how can you tell which of two digit strings is the
larger number? This lets the same solution work for strings of any length.
