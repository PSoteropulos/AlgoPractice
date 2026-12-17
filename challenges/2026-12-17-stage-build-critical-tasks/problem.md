# Stage Build Critical Tasks

**Difficulty:** Medium
**Topic:** Graphs (also: Topological Sort)

## Description

A crew is building the main stage for a music festival. The build is split
into `n` tasks, numbered `0` to `n - 1`. Task `i` takes exactly
`durations[i]` hours of uninterrupted work.

Some tasks must wait for others. You are given a list `deps`, where
`deps[j] = [a, b]` means task `a` must be **completely finished** before task
`b` may start. The same pair may appear more than once, and `a != b` always
holds.

The festival has hired as many crews as it needs, so any number of tasks can
run at the same time. A task may start the moment all of the tasks it waits
for have finished (a task that waits for nothing may start at hour `0`). The
whole build is done when the last task finishes. Let `T` be the **shortest
possible** total build time.

A task is **critical** if delaying its start by even one hour (while every
other task is still scheduled as well as possible) would make the build take
longer than `T`. Equivalently, the task's earliest possible start time equals
its latest start time that still lets the build finish by hour `T`.

Return the indices of all critical tasks in **increasing order**.

If the dependencies contain a cycle, the stage can never be built. In that
case, return an **empty list**. (When there is no cycle, at least one task is
always critical, so an empty list is never a valid answer for a buildable
stage.)

## Examples

### Example 1

**Input:** `durations = [3, 2, 4, 1, 2]`,
`deps = [[0, 1], [0, 2], [1, 3], [2, 3], [3, 4]]`

**Output:** `[0, 2, 3, 4]`

**Explanation:** Scheduling every task as early as possible:

| Task | Waits for | Earliest start | Finish |
|------|-----------|----------------|--------|
| 0    | none      | 0              | 3      |
| 1    | 0         | 3              | 5      |
| 2    | 0         | 3              | 7      |
| 3    | 1, 2      | max(5, 7) = 7  | 8      |
| 4    | 3         | 8              | 10     |

So `T = 10`. Working backwards, task 4 must start by hour `10 - 2 = 8`,
task 3 by `8 - 1 = 7`, task 2 by `7 - 4 = 3`, task 1 by `7 - 2 = 5`, and
task 0 by `min(5, 3) - 3 = 0`. Task 1 could start as late as hour 5 but can
start at hour 3, so it has 2 hours of slack. Every other task has none.

### Example 2

**Input:** `durations = [1, 1, 1]`, `deps = [[0, 1], [1, 2], [2, 0]]`

**Output:** `[]`

**Explanation:** Task 0 waits for task 2, which waits for task 1, which
waits for task 0. None of them can ever start, so the stage cannot be built.

### Example 3

**Input:** `durations = [5, 2, 5, 1]`, `deps = [[1, 3]]`

**Output:** `[0, 2]`

**Explanation:** Tasks 0 and 2 each run alone from hour 0 to hour 5, so
`T = 5`. Tasks 1 and 3 form a short chain that finishes at hour 3. Task 3
can start as late as hour `5 - 1 = 4` and task 1 as late as hour
`4 - 2 = 2`, so both have slack. Tasks 0 and 2 have none, and both are
critical even though they are not connected to each other.

## Constraints

- `1 <= n == durations.length <= 10^5`
- `1 <= durations[i] <= 10^4`
- `0 <= deps.length <= 2 * 10^5`
- `deps[j].length == 2`
- `0 <= a, b < n`, `a != b`
- Duplicate pairs may appear in `deps`.
- The answer's time values fit in a 32-bit signed integer
  (`T <= 10^5 * 10^4 = 10^9`).
- Aim for `O(n + deps.length)` time. A dependency chain can be `10^5` tasks
  long, so a recursive solution may overflow the call stack in some
  languages.

## Follow-up

1. Instead of the critical tasks, return the **slack** (latest start minus
   earliest start) of every task. How little extra work does that take?
2. Suppose only `c` crews are available, so at most `c` tasks can run at
   once. Why does the problem suddenly get much harder? Can you design a
   reasonable greedy heuristic, even if it is not always optimal?
