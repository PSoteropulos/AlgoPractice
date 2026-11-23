# Greenhouse Plot Rectangle

**Difficulty:** Hard
**Topic:** Stacks / Queues (Monotonic Stack)

## Description

A greenhouse floor is divided into an `m x n` grid of soil cells. A soil survey
has measured the fertility of every cell, given as an integer matrix
`fertility`, where `fertility[r][c]` is the fertility of the cell in row `r`
and column `c`.

The gardener wants to lay down a single raised bed. The bed must be an
**axis-aligned rectangle of whole cells** (any number of rows by any number of
columns, at least `1 x 1`), and **every** cell it covers must have fertility
**greater than or equal to** `threshold`.

Return the **largest possible area** (number of cells) of such a bed. If no
cell meets the threshold, return `0`.

## Examples

**Example 1**

```
Input:  fertility = [[5,3,1,4],
                     [4,6,7,3],
                     [2,5,8,9]],
        threshold = 3
Output: 6
```
Explanation: Marking each cell as usable (`#`, fertility `>= 3`) or not (`.`):

```
# # . #
# # # #
. # # #
```

The bed covering rows 1-2 and columns 1-3 (values `6,7,3` and `5,8,9`) is fully
usable and has area `2 x 3 = 6`. A larger bed in a `3 x 4` grid would need to
be `2 x 4`, `3 x 3` or `3 x 4`, and every such rectangle contains the unusable
cell at `(0,2)` or the one at `(2,0)`.

**Example 2**

```
Input:  fertility = [[2,7],
                     [9,1]],
        threshold = 10
Output: 0
```
Explanation: No cell has fertility of at least `10`, so no bed can be placed.

**Example 3**

```
Input:  fertility = [[4,4,4,4,0,4],
                     [0,4,4,4,4,4],
                     [4,4,4,4,4,0]],
        threshold = 4
Output: 9
```
Explanation: Usable cells:

```
# # # # . #
. # # # # #
# # # # # .
```

The longest usable stretch in any single row has length `5` (row 1, columns
1-5), but the square covering rows 0-2 and columns 1-3 is fully usable and has
area `3 x 3 = 9`. No bed of area `10` or more fits: a bed spanning all three
rows can only use columns 1-3, and a bed spanning two rows covers at most `4`
consecutive usable columns (rows 0-1: columns 1-3; rows 1-2: columns 1-4),
giving area at most `8`.

## Constraints

- `m == fertility.length`, `n == fertility[r].length`
- `1 <= m, n <= 200`
- `0 <= fertility[r][c] <= 10^4`
- `0 <= threshold <= 10^4`

## Follow-up

Checking every rectangle directly takes `O(m^2 n^2)` rectangles (or worse if
you scan each one). Can you solve it in `O(m * n)` time? Hint: if you fix the
bottom row of the bed, how tall can the bed be in each column, and what
classic single-row problem does that leave you with?
