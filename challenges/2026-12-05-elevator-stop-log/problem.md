# Elevator Stop Log

**Difficulty:** Easy
**Topic:** Arrays / Strings

## Description

A building's freight elevator records the floor it is on every time it
stops. The log is an integer array `floors`, where `floors[i]` is the floor
of the `i`-th stop. Basement levels are negative, so `-2` is two floors below
the ground floor `0`.

The maintenance crew wants a short summary of the log. The summary splits
the log, from left to right, into **segments** of consecutive stops. Every
stop belongs to exactly one segment, and segments are built greedily:

1. Start a new segment at the first stop that is not yet in a segment.
2. If the next stop is exactly **one floor away** (one above or one below),
   it joins the segment. That first move fixes the segment's
   **direction**: up (`+1`) or down (`-1`).
3. Keep adding stops while each one is exactly one floor from the previous
   stop **in that same direction**. The segment ends at the first stop that
   breaks the pattern (or at the end of the log). That stop is not part of
   the segment; it starts the next one.

Each segment is written as a string:

- A segment with a single stop `x` is written as `"x"`.
- A segment with two or more stops, starting at floor `s` and ending at
  floor `e`, is written as `"s->e"`.

Numbers are written in plain decimal, with a leading `-` for negative floors
and no `+` sign for positive ones.

Return the list of segment strings in log order. An empty log has an empty
summary.

## Examples

### Example 1

**Input:** `floors = [3,4,5,6,9,8,7]`

**Output:** `["3->6", "9->7"]`

**Explanation:** The elevator climbs one floor at a time from 3 to 6. The
jump from 6 to 9 breaks the segment, so 9 starts a new one. From 9 it
descends one floor at a time down to 7.

### Example 2

**Input:** `floors = [1,2,3,2,1,1,0]`

**Output:** `["1->3", "2->1", "1->0"]`

**Explanation:**
- Stops `1, 2, 3` form an upward segment. The move from 3 to 2 goes the
  wrong way, so the segment ends at 3.
- Stop `2` (index 3) starts a new segment. The next stop, 1, is one floor
  below, so the segment goes down. The following stop is 1 again, which is
  not one floor down, so the segment is `"2->1"`.
- Stop `1` (index 5) starts a new segment, and the move to 0 makes it
  `"1->0"`.

Note that the turnaround floor 3 belongs only to the first segment. Floor 3
is not repeated at the start of the second segment.

### Example 3

**Input:** `floors = [-2,-1,5,5,4,2]`

**Output:** `["-2->-1", "5", "5->4", "2"]`

**Explanation:** `-2 -> -1` is one floor up, so it forms a segment. The
first `5` is followed by another `5`. Staying on the same floor is not a
one-floor move, so that `5` is a single-stop segment. The second `5` goes
down to `4`. The jump from 4 to 2 is two floors, so `2` stands alone.

## Constraints

- `0 <= floors.length <= 10^4`
- `-10^4 <= floors[i] <= 10^4`

## Follow-up

Suppose the crew changes the rule: when a segment ends because the elevator
**turned around** (the next stop is one floor away but in the opposite
direction), the turnaround stop is shared by both segments. Under this rule,
`[1,2,3,2,1]` would be summarized as `["1->3", "3->1"]`. A segment that ends
for any other reason still does not share its last stop. How would your scan
change, and how would you handle a log like `[4,5,4,5]`?
