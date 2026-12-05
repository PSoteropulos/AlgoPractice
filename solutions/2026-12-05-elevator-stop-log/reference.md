# Elevator Stop Log — Reference Solution

## Approach

Walk the log once with an index `i` that always points at the first stop of
the next segment.

1. The segment always contains `floors[i]`. Set `j = i` to mark its last stop.
2. If there is a next stop and it is exactly one floor away
   (`abs(floors[i+1] - floors[i]) == 1`), record that difference as the
   segment's `step` (`+1` or `-1`) and move `j` to `i + 1`.
3. Keep moving `j` forward while `floors[j+1] - floors[j] == step`. Any other
   difference ends the segment: `0` (staying put), a jump of two or more
   floors, or a one-floor move in the opposite direction.
4. Write `"x"` if `j == i`, otherwise `"floors[i]->floors[j]"`. Then jump to
   `i = j + 1`, so the stop that broke the pattern starts the next segment
   and no stop is used twice.

The most common mistake is to check only `abs(diff) == 1` for every step.
That merges an up-then-down zigzag like `[4,5,4,5]` into one segment. The
direction has to be fixed by the first move of each segment. Another mistake
is to reuse the turnaround stop as the start of the next segment. The problem
says every stop belongs to exactly one segment.

```python
from typing import List


def summarize_stops(floors: List[int]) -> List[str]:
    out = []
    i, n = 0, len(floors)
    while i < n:
        j = i
        if i + 1 < n and abs(floors[i + 1] - floors[i]) == 1:
            step = floors[i + 1] - floors[i]
            j = i + 1
            while j + 1 < n and floors[j + 1] - floors[j] == step:
                j += 1
        out.append(str(floors[i]) if j == i else f"{floors[i]}->{floors[j]}")
        i = j + 1
    return out
```

## Complexity

- **Time:** `O(n)`. Each stop is visited a constant number of times, because
  `j` only moves forward and `i` jumps past it. Building the output strings
  costs `O(n)` characters in total, since each number has at most 6
  characters.
- **Space:** `O(1)` extra beyond the output list.

## Verified against

All 7 self-check cases in the challenge stubs (3 examples, plus empty log,
single stop, zigzag pairs, extreme floors). I also checked it against an
independent brute-force segmenter on 20,000 random logs with values in
`[-3, 3]`, all of which matched.

## Follow-up sketch

When a segment ends because the next stop is one floor away in the
**opposite** direction, start the next segment at `j` instead of `j + 1`.
Then the turnaround stop appears as the end of one segment and the start of
the next. Every other way of ending a segment still continues from `j + 1`.
Under this rule `[4,5,4,5]` becomes `["4->5", "5->4", "4->5"]`. Every segment
after the first starts on the previous segment's last stop, so the loop still
moves forward at least one stop per segment and stays `O(n)`.
