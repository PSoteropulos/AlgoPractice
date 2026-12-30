# Round Table Sparklers — Reference Solution

## Approach

**Cut the circle at a minimum, then make two greedy passes.**

A guest with the globally lowest cheer score has no lower-scoring neighbor,
so exactly `1` sparkler is right for them no matter what everyone else gets.
That fixed value is a safe place to cut the circle. Rotate the array so this
guest comes first and add a copy of them at the end. The circle is now a
straight row of `n + 1` seats whose two ends are both known to be `1`.

1. **Left to right:** if a guest's score is higher than the previous guest's,
   give them one more than the previous guest. Otherwise give them `1`.
2. **Right to left:** if a guest's score is higher than the next guest's,
   raise them to at least one more than the next guest.
3. Add up everything except the copy at the end.

**Why it is optimal.** Suppose `k` guests in a row, ending at guest `i`, have
strictly rising scores (read from either side). Their sparkler counts must
rise strictly too, starting from at least `1`, so guest `i` needs at least `k`.
The passes give guest `i` exactly the larger of the two run lengths, one from
each side, so nobody gets more than a proven lower bound.

**Why it is valid.** Let `a` and `b` be neighbors with `a` left of `b` and
`cheer[a] < cheer[b]`. The left run of `b` extends the left run of `a`, so it
is one longer. The right run of `a` is just `1`, because the guest to its
right has a higher score. So `b` gets at least `left(a) + 1`, which is more
than `a` gets. The mirrored case is identical.

**Why no run is cut short.** A strictly rising run can only include a global
minimum as its first guest, so no run passes *through* the cut. Runs that
start at the cut guest from either direction are kept whole, because that
guest appears at both ends of the row.

```python
from typing import List


def min_sparklers(cheer: List[int]) -> int:
    n = len(cheer)
    start = cheer.index(min(cheer))
    row = cheer[start:] + cheer[:start + 1]  # the minimum sits at both ends

    count = [1] * (n + 1)
    for i in range(1, n + 1):
        if row[i] > row[i - 1]:
            count[i] = count[i - 1] + 1
    for i in range(n - 1, -1, -1):
        if row[i] > row[i + 1]:
            count[i] = max(count[i], count[i + 1] + 1)

    return sum(count[:n])  # leave out the copy at the end
```

## Complexity

- **Time:** `O(n)` to find the minimum and make the two passes.
- **Space:** `O(n)` for the rotated row and the counts.

For the `O(1)`-space follow-up, start at the same minimum and walk around once
using indices modulo `n`. Track the length of the current climb, the length of
the current descent, and the height of the last peak. Each step down adds one
sparkler to every guest already in the descent, and adds one more to the peak
once the descent grows as long as the climb.

The answer can reach `n(n + 1) / 2 ≈ 5 · 10^9` when the scores rise all the way
around the table, so C#, Java and Go use a 64-bit total.

The solution was checked against a brute force that tries every possible
handout, on 1,500 random tables of 3 to 6 guests. It also passes all self-check
cases in `challenges/2026-12-30-round-table-sparklers/`.
