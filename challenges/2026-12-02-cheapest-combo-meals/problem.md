# Cheapest Combo Meals

**Difficulty:** Medium
**Topic:** Heaps

## Description

A diner lets customers build a combo meal by picking exactly **one main**
and exactly **one side**. The price of a combo is simply the price of its
main plus the price of its side.

You are given two integer arrays, `mains` and `sides`, holding the price of
every main and every side on the menu, and an integer `k`. The arrays are
**not necessarily sorted**, and the same price may appear more than once.

Two combos are considered **different** if they use a different main *item*
or a different side *item* (i.e. a different index in `mains` or in
`sides`), even if their prices happen to match. So if two mains both cost
`1`, pairing each of them with the same side gives two separate combos.

There are `mains.length * sides.length` combos in total. Return the prices
of the `k` cheapest combos, in **non-decreasing order**. If `k` is larger
than the total number of combos, return the prices of **all** combos in
non-decreasing order.

Because only prices are returned, the answer is unique even when several
combos share a price.

## Examples

### Example 1

**Input:** `mains = [3, 8, 12]`, `sides = [2, 4, 9]`, `k = 4`

**Output:** `[5, 7, 10, 12]`

**Explanation:** All nine combo prices, sorted, are
`5 (3+2), 7 (3+4), 10 (8+2), 12 (3+9), 12 (8+4), 14 (12+2), 16 (12+4), 17 (8+9), 21 (12+9)`.
The four cheapest are `5, 7, 10, 12`. Note that `12` appears twice in the
full list but only one copy fits within the first four.

### Example 2

**Input:** `mains = [5, 1, 1]`, `sides = [2, 6]`, `k = 3`

**Output:** `[3, 3, 7]`

**Explanation:** The two mains priced `1` are different items, so pairing
each with the side priced `2` gives two separate combos costing `3`. The
next cheapest price is `7`, which three different combos share (`1+6`,
`1+6`, and `5+2`); only one of them is needed to reach `k = 3`.

### Example 3

**Input:** `mains = [10]`, `sides = [4, 1]`, `k = 5`

**Output:** `[11, 14]`

**Explanation:** Only `1 * 2 = 2` combos exist, which is fewer than `k`, so
both prices are returned in non-decreasing order.

## Constraints

- `1 <= mains.length, sides.length <= 10^5`
- `1 <= mains[i], sides[j] <= 10^6`
- `1 <= k <= 10^4`

## Follow-up

Building and sorting all `mains.length * sides.length` prices would mean up
to `10^10` combos. Can you produce the answer in
`O(n log n + m log m + k log k)` time, where the heap never holds more than
`O(k)` entries, no matter how large the menus are?
