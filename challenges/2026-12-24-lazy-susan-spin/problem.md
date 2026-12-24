# Lazy Susan Spin

**Difficulty:** Medium
**Topic:** Arrays / Strings (circular array, range counting)

## Description

`n` guests sit around a circular table, in seats numbered `0` to `n - 1`
clockwise. In the middle is a lazy Susan (a turntable) holding `n` dishes.
At the start, dish `d` is directly in front of seat `d`.

Spinning the lazy Susan by `r` steps moves every dish `r` seats clockwise, so
dish `d` ends up in front of seat `(d + r) % n`.

You are given two integer arrays of length `n`:

- `want[i]` is the one dish that guest `i` wants. Several guests may want the
  same dish, and some dishes may not be wanted by anyone.
- `reach[i]` is how far guest `i` can reach. The guest in seat `i` can take
  any dish that is in front of a seat at most `reach[i]` seats away from
  seat `i`, in either direction around the table. A reach of `0` means only
  the dish directly in front of them.

The lazy Susan is spun **once**, by some `r` with `0 <= r <= n - 1`, and then
stays still. A guest is **happy** if they can reach the dish they want.
Guests share, so one dish can make any number of guests happy.

Return an array `[r, happy]` where:

- `happy` is the **largest** number of guests that one spin can make happy, and
- `r` is the **smallest** spin that makes that many guests happy.

## Examples

### Example 1

**Input:** `want = [1, 2, 3, 0, 3, 4]`, `reach = [0, 1, 0, 1, 0, 2]`

**Output:** `[5, 4]`

**Explanation:** These are the spins that make each guest happy:

| Guest | Wants dish | Reach | Happy when `r` is |
|-------|------------|-------|-------------------|
| 0 | 1 | 0 | 5 |
| 1 | 2 | 1 | 4, 5, 0 |
| 2 | 3 | 0 | 5 |
| 3 | 0 | 1 | 2, 3, 4 |
| 4 | 3 | 0 | 1 |
| 5 | 4 | 2 | 5, 0, 1, 2, 3 |

Spinning by 5 makes guests 0, 1, 2, and 5 happy. No other spin makes more
than two guests happy.

### Example 2

**Input:** `want = [0, 0, 2, 2]`, `reach = [0, 0, 0, 0]`

**Output:** `[0, 2]`

**Explanation:** With no spin, guests 0 and 2 are happy. Spinning by 1 makes
guests 1 and 3 happy instead. Both spins make two guests happy, so the
smaller one is returned.

### Example 3

**Input:** `want = [3, 3, 3, 4, 3]`, `reach = [0, 2, 1, 0, 9]`

**Output:** `[4, 4]`

**Explanation:** With five seats, nothing is ever more than two seats away,
so guests 1 and 4 can reach every dish and are always happy. Guest 0 needs
`r = 2`, guest 2 needs `r` to be 3, 4, or 0, and guest 3 needs `r = 4`.
Spinning by 4 makes everyone except guest 0 happy.

## Constraints

- `1 <= n == want.length == reach.length <= 10^5`
- `0 <= want[i] <= n - 1`
- `0 <= reach[i] <= 10^5` (a reach may be larger than the table)
- Trying every spin for every guest takes about `10^10` steps at the largest
  size. Aim for `O(n)` time.

## Follow-up

1. Suppose the lazy Susan can be turned clockwise or counterclockwise. Among
   the spins that make the most guests happy, how would you find the one that
   needs the fewest steps in either direction?
2. Suppose guests keep changing their minds: each update replaces one guest's
   `want` and `reach`, and after each update you must report the best
   `happy` value. Which data structure would avoid a full recount every time?
