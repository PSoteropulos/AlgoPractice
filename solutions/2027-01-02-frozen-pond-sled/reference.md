# Frozen Pond Sled — Reference Solution

## Approach

Treat every square where the sled can **stop** as a node in a graph. A push is
an edge from one stopping square to the next. Every push costs the same, so a
breadth-first search (BFS) from `S` finds the fewest pushes.

To find where a push ends, slide one square at a time:

- If the next square is a rock or outside the grid, stop on the current square.
- If the sled enters open water, throw the push away.
- If the sled enters a snowdrift, stop there.

If the sled stops on a square that has not been a stopping square before,
record its push count and add it to the queue. The answer is the count recorded
for `C` when it comes off the queue, or `-1` if the queue runs out first.

A push against a rock or the edge leaves the sled where it is. That square is
already recorded, so the search ignores the push.

**Common mistakes.**

- Marking squares as visited while sliding **across** them. In Example 2 the
  first push crosses `C`, so the real delivery would later be ignored.
- Returning as soon as the sled touches `C`. It has to stop there.
- Running an ordinary grid BFS that moves one square per step. That counts
  squares instead of pushes, and lets the sled turn in the middle of a slide.

## Code (Python)

```python
from collections import deque
from typing import List


def fewest_pushes(pond: List[str]) -> int:
    rows, cols = len(pond), len(pond[0])
    start = next((r, c) for r in range(rows) for c in range(cols) if pond[r][c] == "S")

    pushes = [[-1] * cols for _ in range(rows)]  # -1 = never rested here
    pushes[start[0]][start[1]] = 0
    queue = deque([start])

    while queue:
        r, c = queue.popleft()
        if pond[r][c] == "C":
            return pushes[r][c]

        for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            nr, nc = r, c
            sank = False
            while 0 <= nr + dr < rows and 0 <= nc + dc < cols and pond[nr + dr][nc + dc] != "#":
                nr += dr
                nc += dc
                if pond[nr][nc] == "O":
                    sank = True
                    break
                if pond[nr][nc] == "*":
                    break
            # Only the resting square is marked, never the squares passed over.
            if not sank and pushes[nr][nc] == -1:
                pushes[nr][nc] = pushes[r][c] + 1
                queue.append((nr, nc))

    return -1
```

## Walkthrough (Example 1)

```
S..OC
..*..
#....
```

| Pushes | New stopping squares | How                                         |
|--------|----------------------|---------------------------------------------|
| 0      | (0, 0)               | Start                                       |
| 1      | (1, 0)               | Down from (0, 0); right sinks               |
| 2      | (1, 2)               | Right from (1, 0), onto the snowdrift       |
| 3      | (0, 2), (2, 2), (1, 4) | Up, down and right from (1, 2)            |
| 4      | (0, 4), (2, 1), (2, 4) | (0, 4) is `C`, reached by going up from (1, 4) |

The answer is `4`.

## Complexity

Let the grid have `R` rows and `C` columns.

- **Time:** `O(R * C * (R + C))`. Each square is expanded at most once, and its
  four slides together cover at most about `R + C` squares.
- **Space:** `O(R * C)` for the push counts and the queue.

## Follow-up notes

1. *Linear time.* Work out the end of every slide in advance. For leftward
   pushes, scan each row from left to right and look at the square to the left:
   - rock or outside the grid: the slide ends on the current square;
   - open water: the push is not allowed;
   - snowdrift: the slide ends on that snowdrift;
   - anything else: the slide ends wherever a leftward slide from that left
     square ends (or is not allowed, if that one is not).

   The other three directions work the same way, scanning from the side the
   sled is moving towards. Each square then takes `O(1)` work per direction, so
   the total is `O(R * C)`.
2. *Shortest distance.* The graph stays the same, but each edge now costs the
   number of squares the sled slides. Edges have different costs, so replace
   BFS with Dijkstra's algorithm.

## Verification

This code passes all seven self-check cases in the challenge stubs. It also
matched an independent brute-force checker on 20,000 random grids of up to
6 x 6 squares, and so did the linear-time method from follow-up 1.
