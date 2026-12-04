# Rival Trivia Teams

**Difficulty:** Medium
**Topic:** Union-Find

## Description

A pub is hosting a trivia night with `n` players, numbered `0` to `n - 1`.
Every player will end up on exactly one of **two** teams, Team Red or Team
Blue. Nobody knows the final line-up yet. A team is allowed to be empty, and
it doesn't matter which team gets which color.

Throughout the evening the host overhears a stream of gossip about the
line-up. The gossip arrives as a list `clues`, where
`clues[i] = [a, b, rel]`:

- `rel = 0` means "players `a` and `b` are on the **same** team".
- `rel = 1` means "players `a` and `b` are on **different** teams".

The host goes through the clues **in order** and keeps a set of *accepted*
clues, which starts out empty. For each clue:

- If at least one way to split all `n` players into two teams satisfies
  every accepted clue **and** this new clue, the clue is **accepted**.
- Otherwise the clue contradicts what is already accepted. It is
  **rejected** and has no effect on any later decisions.

A clue may mention the same player twice (`a == b`). "Player `a` is on the
same team as themselves" is always true. "Player `a` is on a different team
from themselves" can never be true, so that clue is always rejected.

Return the indices of all rejected clues in **increasing order**. Return an
empty list if every clue is accepted.

## Examples

### Example 1

**Input:** `n = 4`, `clues = [[0,1,1],[1,2,1],[0,2,0],[2,3,1],[0,3,0]]`

**Output:** `[4]`

**Explanation:**
- Clue 0: `0` and `1` are on different teams. Accepted.
- Clue 1: `1` and `2` are on different teams. Accepted. With only two teams,
  this already forces `0` and `2` onto the same team.
- Clue 2: `0` and `2` are on the same team. It agrees with what is already
  forced, so it is accepted (it is redundant, not contradictory).
- Clue 3: `2` and `3` are on different teams. Accepted. Now `3` must be on
  the opposite team from `0`.
- Clue 4: `0` and `3` are on the same team. This is impossible, so it is
  rejected.

### Example 2

**Input:** `n = 3`, `clues = [[0,1,1],[1,2,1],[2,0,1],[0,2,0]]`

**Output:** `[2]`

**Explanation:** After clues 0 and 1, players `0` and `2` must share a team,
so clue 2 ("`2` and `0` differ") is rejected. A rejected clue is
**forgotten**, so clue 3 ("`0` and `2` share a team") is checked only
against clues 0 and 1. It agrees with them and is accepted.

### Example 3

**Input:** `n = 5`, `clues = [[3,3,1],[0,4,0],[4,0,1],[1,2,1],[2,1,1],[3,3,0]]`

**Output:** `[0, 2]`

**Explanation:**
- Clue 0 puts player `3` on a different team from themselves. Always
  rejected.
- Clue 1 (`0` and `4` together) is accepted, so clue 2 (`4` and `0` apart)
  is rejected.
- Clue 3 is accepted. Clue 4 repeats it with the players swapped and is
  also accepted.
- Clue 5 is trivially true and accepted.

## Constraints

- `1 <= n <= 10^5`
- `0 <= clues.length <= 2 * 10^5`
- `clues[i].length == 3`
- `0 <= a, b < n`
- `rel` is `0` or `1`

## Follow-up

When all the clues have been processed, how many different ways are there to
assign every player to Team Red or Team Blue so that every accepted clue holds?
Here the colors **do** matter, so swapping Red and Blue gives a different
assignment. Can you return the count modulo `10^9 + 7` with only a small
amount of extra work?
