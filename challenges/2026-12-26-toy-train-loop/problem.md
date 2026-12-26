# Toy Train Loop

**Difficulty:** Medium
**Topic:** Backtracking (grid path, pruning)

## Description

You unwrapped a toy train set and want to build a closed track on a floor
marked out as an unlimited square grid. The box contains three kinds of track
pieces, and each piece fills exactly one grid cell:

- `S` (straight): the train leaves the cell in the direction it was already
  heading.
- `L` (left curve): the train turns 90 degrees to its left inside the cell,
  then leaves.
- `R` (right curve): the train turns 90 degrees to its right inside the cell,
  then leaves.

You lay the pieces one at a time. The first piece goes in a fixed start cell,
which the train enters heading **east**. Each later piece goes in the
neighboring cell that the train enters when it leaves the previous piece.

A layout is written as the string of pieces in the order they were laid. It is
a **valid loop** if all of these hold:

1. Every piece in the box is used.
2. No cell holds more than one piece.
3. When the train leaves the last piece, it enters the start cell heading
   east, so it can keep driving around the track forever.

Given three integers `straight`, `left`, and `right`, the number of pieces of
each kind, return the number of different strings that are valid loops.

Pieces of the same kind are identical. Strings that draw the same shape but
begin at different points of it are different strings, and are counted
separately.

## Examples

### Example 1

**Input:** `straight = 2, left = 4, right = 0`

**Output:** `3`

**Explanation:** The only possible shape is a ring around the edge of a
2-by-3 block of cells. The valid strings are `LLSLLS`, `LSLLSL`, and
`SLLSLL`. The ring has six pieces, but starting at opposite points of it
gives the same string, so there are three strings and not six.

### Example 2

**Input:** `straight = 2, left = 5, right = 1`

**Output:** `8`

**Explanation:** One valid string is `SLLRLLSL`. Numbering the cells in the
order the pieces are laid (north is up), it looks like this:

```
6 5 .
7 4 3
8 1 2
```

Piece 8 is a left curve that the train enters heading south, so the train
leaves it heading east, back into cell 1. Starting from each of the eight
pieces of this shape gives eight different strings, and no other shape uses
these pieces.

### Example 3

**Input:** `straight = 0, left = 4, right = 4`

**Output:** `0`

**Explanation:** A string such as `LLLLRRRR` does bring the train back to the
start cell heading east, but the fifth piece would have to go in the start
cell, which is already filled. No other order works either.

## Constraints

- `0 <= straight, left, right <= 18`
- `1 <= straight + left + right <= 18`
- There are up to `3^18` (about 387 million) strings of 18 pieces, so avoid
  building every string and checking it afterwards. Look for ways to abandon
  a partial track early.

## Follow-up

1. Some piece counts can be rejected with one line of arithmetic, before any
   search. What must be true of `left` and `right` in every valid loop, and
   why?
2. How would you count distinct **shapes** instead, treating two loops as the
   same if one can be slid or rotated on the floor to match the other,
   whichever piece is laid first?
