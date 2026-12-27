# Full-Box Ornament Runs

**Difficulty:** Hard
**Topic:** Hashing (Prefix States / Randomized Hashing)

## Description

The holidays are over, and a shop is packing away its ornaments. The
ornaments sit in one long row on a conveyor belt. `designs[i]` is the design
number of the ornament at position `i`.

Every storage box has exactly `k` slots, and a box may only be closed when it
holds **`k` ornaments of the same design**. Half-filled and mixed boxes are
not allowed.

A packer picks one **run**: a non-empty block of consecutive ornaments. The
run is **clean** if all of its ornaments can be packed into closed boxes with
nothing left over. The order of ornaments inside the run does not matter, and
one design may fill several boxes.

Return the number of clean runs. Two runs are different if they start or end
at different positions, even if their contents look the same.

## Examples

### Example 1

**Input:** `designs = [4, 4, 7, 7, 4, 4]`, `k = 2`

**Output:** `7`

**Explanation:** Writing `i..j` for the run from position `i` to position `j`
(both included), the clean runs are:

| Run    | Ornaments          | Boxes                  |
|--------|--------------------|------------------------|
| `0..1` | `4, 4`             | one box of `4`         |
| `2..3` | `7, 7`             | one box of `7`         |
| `4..5` | `4, 4`             | one box of `4`         |
| `0..3` | `4, 4, 7, 7`       | one of `4`, one of `7` |
| `1..4` | `4, 7, 7, 4`       | one of `4`, one of `7` |
| `2..5` | `7, 7, 4, 4`       | one of `4`, one of `7` |
| `0..5` | `4, 4, 7, 7, 4, 4` | two of `4`, one of `7` |

### Example 2

**Input:** `designs = [1, 2, 1, 2, 2, 1, 1]`, `k = 3`

**Output:** `2`

**Explanation:** The clean runs are `0..5` and `1..6`. Each one holds three
ornaments of design `1` and three of design `2`.

### Example 3

**Input:** `designs = [6, 1, 6, 1, 6]`, `k = 3`

**Output:** `0`

**Explanation:** The only run with three ornaments of design `6` is the whole
row, but it also contains two ornaments of design `1`, which cannot fill a
box. A run of length `3` is not clean just because its length is a multiple
of `k`.

## Constraints

- `1 <= designs.length <= 2 * 10^5`
- `1 <= designs[i] <= 10^9`
- `1 <= k <= designs.length`
- There may be as many distinct designs as there are ornaments.
- The answer can exceed the 32-bit integer range. It always fits in a 64-bit
  signed integer, and in a JavaScript `number` without losing precision.
- Aim for about `O(n)` or `O(n log n)` time. Checking every run is too slow,
  and so is comparing a full table of counts at every position. A randomized
  solution is fine if its chance of a wrong answer is negligible.

## Follow-up

1. If your solution is randomized, can you find a **deterministic** one that
   runs in `O(n log n)` expected time? If it is already deterministic, can
   you simplify it by allowing randomness?
2. Suppose there are at most `20` distinct designs, and a run is now also
   accepted if packing it leaves **exactly one** ornament over. How would you
   count the accepted runs?
