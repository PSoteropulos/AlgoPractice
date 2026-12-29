# Countdown Letter Rail

**Difficulty:** Medium
**Topic:** Tries

## Description

At a New Year's Eve party, messages are spelled out on a wall-mounted **letter
rail**. The rail is closed on the left and open on the right, so letter tiles
can only be handled at the right end. One **move** is either:

- sliding one tile of your choice onto the right end, or
- taking the rightmost tile off.

There are plenty of tiles for every letter.

The rail currently reads `start`, which may be the empty string. Before
midnight, every string in `messages` must be **shown** at least once. A message
is shown at any moment when the whole rail reads exactly that message. This
includes the moment before the first move, as well as moments when you are
only passing through on the way to another message.

You may show the messages in **any order**, and the rail may be left in **any
state** at the end.

Return the **minimum number of moves** needed to show every message.

## Examples

### Example 1

**Input:** `start = "", messages = ["snow", "snack", "sale"]`

**Output:** `15`

**Explanation:** One best plan:

| Step                             | Moves | Rail reads |
|----------------------------------|-------|------------|
| Add `s`, `a`, `l`, `e`           | 4     | `sale`     |
| Take off 3 tiles                 | 3     | `s`        |
| Add `n`, `o`, `w`                | 3     | `snow`     |
| Take off 2 tiles                 | 2     | `sn`       |
| Add `a`, `c`, `k`                | 3     | `snack`    |

The total is `4 + 3 + 3 + 2 + 3 = 15`.

### Example 2

**Input:** `start = "party", messages = ["parade", "part", "park"]`

**Output:** `7`

**Explanation:** Take off `y` to show `part` (1 move). Swap `t` for `k` to show
`park` (2 moves). Take off `k`, then add `a`, `d`, `e` to show `parade`
(4 moves). The total is `1 + 2 + 4 = 7`. The tiles `par` never leave the rail.

### Example 3

**Input:** `start = "cheers", messages = ["cheers"]`

**Output:** `0`

**Explanation:** The rail already shows the only message.

## Constraints

- `0 <= start.length <= 10^5`
- `1 <= messages.length <= 10^5`
- `1 <= messages[i].length <= 10^5`
- The total length of `start` and all messages together is at most `2 * 10^5`.
- `start` and `messages[i]` contain only lowercase English letters.
- All strings in `messages` are distinct. `start` may be equal to one of them.
- A single message may be very long, so deep recursion can overflow the call
  stack in some languages.

## Follow-up

Return an order in which to show the messages that achieves the minimum, not
just the number of moves. Can you still do it in time proportional to the total
number of letters?
