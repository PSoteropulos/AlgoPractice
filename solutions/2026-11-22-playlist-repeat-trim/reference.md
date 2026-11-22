# Playlist Repeat Trim — Reference Solution

## Approach

Flip the question around: rather than asking what is left after the cut,
ask what the cut must contain.

Let `total[a]` be how many times artist `a` appears in the whole playlist.
After cutting a block, artist `a` appears `total[a] - inBlock[a]` times, so the
rule holds exactly when

```
inBlock[a] >= total[a] - cap      for every artist a
```

For an artist with `total[a] <= cap` this is automatically true. For every
other artist, define `need[a] = total[a] - cap > 0`. The problem is now:
**find the shortest contiguous window that contains at least `need[a]` copies
of every over-cap artist.** That is a classic minimum covering window, solved
with two pointers:

1. If no artist is over the cap, return `0` (cut nothing).
2. Sweep `r` from left to right, adding `songs[r]` to the window counts.
   Track `missing`, the number of over-cap artists whose requirement is not
   yet met.
3. Whenever `missing == 0`, the window `[l, r]` is valid: record its length,
   then shrink from the left (`l += 1`) until it stops being valid.

Each pointer only moves forward, so every index enters and leaves the window
at most once. Shrinking is safe because if `[l, r]` is valid then any larger
window is valid too, so the shortest valid window ending at `r` is found by
pushing `l` as far right as possible.

Common pitfalls:

- Thinking greedily about prefixes/suffixes ("keep the longest distinct
  prefix") misses blocks in the middle. Example 3 needs the reformulation.
- Artists that are not over the cap don't matter; counting them toward
  `missing` (or treating `need = 0` as a requirement to meet) gives wrong
  answers or wasted work.
- Artist IDs go up to `10^9`, so use a hash map rather than an array of
  counts.

## Code (Python)

```python
from collections import Counter
from typing import List


def min_trim_length(songs: List[int], cap: int) -> int:
    total = Counter(songs)
    need = {a: c - cap for a, c in total.items() if c > cap}
    if not need:
        return 0

    have = Counter()
    missing = len(need)       # over-cap artists whose need is not yet met
    best = len(songs)         # cutting everything always works
    left = 0

    for right, artist in enumerate(songs):
        if artist in need:
            have[artist] += 1
            if have[artist] == need[artist]:
                missing -= 1

        while missing == 0:
            best = min(best, right - left + 1)
            out = songs[left]
            if out in need:
                if have[out] == need[out]:
                    missing += 1
                have[out] -= 1
            left += 1

    return best
```

## Complexity

- **Time:** `O(n)`. One pass to count, then each index is added to and
  removed from the window at most once.
- **Space:** `O(k)`, where `k` is the number of distinct artists (the
  `total`, `need` and `have` maps).

## Verification

Checked against all self-check cases in the challenge folder (examples plus
edge cases, including 10^5 copies of a single artist) and against a brute
force that tries every block on 20,000 random small playlists.
