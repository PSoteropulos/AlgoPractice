# Frozen Pond Sled

**Difficulty:** Medium
**Topic:** Graphs (also: Breadth-First Search, Grids)

## Description

A frozen pond is drawn as a grid, given as a list of equal-length strings
`pond`. Each character is one square:

| Character | Meaning                                                    |
|-----------|------------------------------------------------------------|
| `.`       | Smooth ice                                                 |
| `#`       | A rock. The sled can never enter this square.              |
| `*`       | A snowdrift. A sled that enters this square stops on it.   |
| `O`       | Open water (capital letter O). A sled that enters it sinks.|
| `S`       | The sled's starting square. The ice here is smooth.        |
| `C`       | The square next to the cabin. The ice here is smooth too.  |

You move the sled by **pushing** it up, down, left or right. A pushed sled
keeps sliding in that direction, one square at a time, until one of these
things happens:

- The next square is a rock or lies outside the grid. The sled stops where it
  is.
- It enters a snowdrift. The sled stops on the snowdrift. It can be pushed
  again from there in any direction.
- It enters open water. The sled is lost, so a push that ends this way is
  **not allowed**.

You can push the sled again only after it has stopped, and you cannot stop it
early. The sled is delivered only when it **stops** on `C`. Sliding across `C`
without stopping does not count.

Return the **fewest pushes** needed to deliver the sled, or `-1` if it cannot
be done.

## Examples

### Example 1

**Input:**

```
pond = ["S..OC",
        "..*..",
        "#...."]
```

**Output:** `4`

**Explanation:** Squares are written as (row, column), counting from 0. Pushing
right at the start would sink the sled at (0, 3), so that push is not allowed.
Instead:

1. Down: the sled stops at (1, 0), because there is a rock below it.
2. Right: it stops on the snowdrift at (1, 2).
3. Right: it slides to the edge at (1, 4).
4. Up: it stops at the edge at (0, 4), which is `C`.

### Example 2

**Input:**

```
pond = ["S.C..",
        ".....",
        "..*.."]
```

**Output:** `3`

**Explanation:** Pushing right at the start slides the sled across `C` and on
to (0, 4), which does not count. Push down to (2, 0), right onto the snowdrift
at (2, 2), then up. The sled stops at the top edge at (0, 2), which is `C`.

### Example 3

**Input:**

```
pond = ["S...",
        "..C.",
        "...."]
```

**Output:** `-1`

**Explanation:** With no rocks or snowdrifts, the sled only ever stops in the
four corners.

## Constraints

- `1 <= pond.length, pond[i].length <= 200`
- All rows have the same length.
- `pond` contains only the characters `.`, `#`, `*`, `O`, `S` and `C`.
- `S` and `C` each appear exactly once.

## Follow-up

1. Suppose the grid has up to `10^6` squares in total and may be very long and
   thin. Can you still solve it in time proportional to the number of squares,
   however far each push slides?
2. Suppose you want the sled to **travel** as few squares as possible, and the
   number of pushes does not matter. What has to change?
