# Patio Paver Layouts

**Difficulty:** Hard
**Topic:** Backtracking (exhaustive search, canonical placement order)

## Description

A landscaper is paving a small rectangular patio, drawn as a grid of
`rows x cols` cells. The plan is the array of strings `patio`, where
`patio[r][c]` is:

- `'.'` — open ground that **must** be paved, or
- `'#'` — a planter that must stay uncovered.

Two kinds of pavers are on hand:

- **Brick pavers** cover a `1 x 2` block of cells. They can be laid
  horizontally (two cells side by side in one row) or vertically (two cells
  stacked in one column). The supply is unlimited.
- **Slab pavers** cover a `2 x 2` block of cells. Only `maxSquares` of them
  are available, so a layout may use **at most** `maxSquares` slabs (fewer,
  or none, is fine).

A **layout** is a set of pavers placed on the grid such that:

- every paver lies fully inside the grid and covers only open cells,
- no two pavers overlap, and
- every open cell is covered by exactly one paver.

Return the **number of different layouts**. Two layouts are different if
there is a paver in one of them that is not in the other, at the same
cells, with the same kind. Pavers of one kind are all the same, so it does
not matter *which* brick or slab goes where. Rotating or mirroring the
patio does not merge layouts: each layout of the given grid counts once.

Note that a slab and two bricks covering the same `2 x 2` block are
different layouts. If the patio has no open cells, there is exactly one
layout: the empty one.

## Examples

**Example 1**

```
Input:  patio = ["...",
                 "..."], maxSquares = 1
Output: 5
```
Explanation: Using bricks only, a `2 x 3` patio has 3 layouts:
three vertical bricks; one vertical brick on the left and two horizontal
bricks on the right; or two horizontal bricks on the left and one vertical
brick on the right. With one slab, the slab covers columns 0-1 (and a
vertical brick covers column 2), or it covers columns 1-2 (and a vertical
brick covers column 0). That is 2 more, for a total of `3 + 2 = 5`.

**Example 2**

```
Input:  patio = ["....",
                 "...."], maxSquares = 1
Output: 10
```
Explanation: Bricks alone give 5 layouts of a `2 x 4` patio. Layouts with
exactly one slab:

- slab on columns 0-1: columns 2-3 form a `2 x 2` block left for bricks,
  which can be two vertical or two horizontal bricks — 2 layouts;
- slab on columns 1-2: columns 0 and 3 each need a vertical brick — 1
  layout;
- slab on columns 2-3: like the first case, mirrored — 2 layouts.

That is `5 + 5 = 10`. Two slabs (columns 0-1 and 2-3) would make an 11th
layout, but only one slab is available.

**Example 3**

```
Input:  patio = ["...",
                 ".#.",
                 "..."], maxSquares = 3
Output: 2
```
Explanation: The 8 open cells form a ring around the planter. No `2 x 2`
block of open cells exists, so slabs cannot be used even though 3 are
available. Walking around the ring, each brick covers two neighbouring
cells, so the bricks must pair the cells up alternately. There are exactly
two ways to do that.

## Constraints

- `1 <= rows, cols <= 6`, where `rows = patio.length` and
  `cols = patio[i].length` (all rows have the same length)
- `patio[r][c]` is either `'.'` or `'#'`
- `0 <= maxSquares <= 9`
- The answer fits in a 32-bit signed integer. (Each paver covers at least
  2 of at most 36 cells, so a layout has at most 18 pavers. A search that
  always places a paver on the first uncovered cell makes at most 3 choices
  per paver, so there are at most `3^18 < 2^31` layouts.)

## Follow-up

Your search must count each layout **exactly once**. If you let the search
place any paver anywhere, the same layout is reached in many different
orders. What rule about *where* to place the next paver removes the
duplicates without any extra bookkeeping?

For larger patios (say `12 x 12`) plain backtracking is too slow. Can you
turn the search into a dynamic program over a "broken profile" (which cells
of the next row are already covered), with one more state dimension for the
number of slabs used so far?
