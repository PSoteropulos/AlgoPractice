# Sidewalk Shovel Meetup

**Difficulty:** Easy
**Topic:** Two Pointers (opposite ends)

## Description

After a snowstorm, two neighbors clear the long sidewalk that runs between
their houses. The sidewalk is split into `n` segments, numbered `0` to
`n - 1` from west to east. Segment `i` holds `snow[i]` units of snow.

- **Ana** lives at the west end. She shovels `anaSpeed` units of snow per
  minute.
- **Ben** lives at the east end. He shovels `benSpeed` units of snow per
  minute.

So segment `i` takes Ana `snow[i] / anaSpeed` minutes and takes Ben
`snow[i] / benSpeed` minutes. These times do not have to be whole numbers.

Both start at minute `0` and follow these rules:

1. Whenever a neighbor is free (at minute `0`, or the moment they finish a
   segment), they **immediately** start the nearest segment on their own side
   that **nobody has started yet**. For Ana that is the westernmost
   unstarted segment. For Ben it is the easternmost one.
2. Whoever starts a segment shovels all of it alone. Nobody helps on a
   segment that someone else has started.
3. If both become free at **exactly the same moment** and only **one**
   unstarted segment is left, **Ana** takes it.
4. Walking along the sidewalk takes no time.

Once every segment has been started, the work is split. Return an array
`[anaCount, benCount]`: the number of segments Ana shoveled and the number
Ben shoveled.

## Examples

### Example 1

**Input:** `snow = [2, 4, 1, 3, 2]`, `anaSpeed = 1`, `benSpeed = 1`

**Output:** `[2, 3]`

**Explanation:**

| Minute | Event |
|--------|-------|
| 0 | Ana starts segment 0 (done at 2). Ben starts segment 4 (done at 2). |
| 2 | Both are free and two segments are left. Ana starts segment 1 (done at 6). Ben starts segment 3 (done at 5). |
| 5 | Ben is free first and starts segment 2 (done at 6). |

Every segment has been started. Ana shoveled segments 0 and 1. Ben shoveled
segments 4, 3 and 2.

### Example 2

**Input:** `snow = [3, 3, 3, 3, 3, 3]`, `anaSpeed = 1`, `benSpeed = 2`

**Output:** `[2, 4]`

**Explanation:** Each segment takes Ana `3` minutes and Ben `1.5` minutes.

| Minute | Event |
|--------|-------|
| 0   | Ana starts segment 0 (done at 3). Ben starts segment 5 (done at 1.5). |
| 1.5 | Ben starts segment 4 (done at 3). |
| 3   | Both are free and two segments are left. Ana starts segment 1 (done at 6). Ben starts segment 3 (done at 4.5). |
| 4.5 | Ben starts segment 2 (done at 6). |

### Example 3

**Input:** `snow = [1, 2, 1]`, `anaSpeed = 1`, `benSpeed = 1`

**Output:** `[2, 1]`

**Explanation:** At minute `0` Ana starts segment 0 and Ben starts segment 2.
Both finish at minute `1`. Only segment 1 is left, so by rule 3 Ana takes it.

## Constraints

- `1 <= n == snow.length <= 10^5`
- `1 <= snow[i] <= 10^4`
- `1 <= anaSpeed, benSpeed <= 100`
- Aim for `O(n)` time and `O(1)` extra space.
- Finish times can be fractions. Floating-point times can give the wrong
  answer when two finish times are equal. Compare times exactly using
  integers. The intermediate values can exceed `2^31 - 1`.

## Follow-up

1. Also return the minute at which the **whole sidewalk is clear** (the
   later of the two final finish times), as a reduced fraction
   `[numerator, denominator]`.
2. Suppose a neighbor must also walk to each new segment, at one segment
   per minute. Do the two pointers still work? What state would you need
   to track?
