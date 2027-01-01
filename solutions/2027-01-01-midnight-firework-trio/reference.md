# Midnight Firework Trio — Reference Solution

## Approach

There may be 200,000 shows, but there are at most `2^14 = 16384` different sets
of tubes. So work with sets of tubes instead of shows, and build up from one
show to two to three.

**One show.** For every set of tubes `S`, let

```
single[S] = the loudest show whose tubes all lie inside S (0 if none)
```

Start with the loudest show whose mask is *exactly* `S`. Then handle the tubes
one at a time: every set that contains tube `b` also takes over the value of
the same set without `b`. After all `m` tubes, `single[S]` covers every subset
of `S`.

**Two shows.** Let `pair[S]` be the best value of two shows that fit inside `S`
without sharing a tube. Split `S` into two parts, `T` and `S ^ T`, and give one
part to each show:

```
pair[S] = max over subsets T of S of  single[T] + single[S ^ T]
```

Only splits where both values are nonzero count. The two parts have no tube in
common, and every show uses at least one tube, so this can never pick the same
show twice.

**Three shows.** Fix one show `i`. The other two must fit inside the tubes it
leaves free, so the best trio containing show `i` is
`cheers[i] + pair[full ^ tubes[i]]`, where `full = 2^m - 1`.

**Listing the subsets of `S`.** Start with `T = S` and repeat
`T = (T - 1) & S` until `T` is `0`. Over all `S`, this takes `3^m` steps in
total, because each tube is in one of three states: in `T`, in `S` but not in
`T`, or outside `S`. For `m = 14` that is about 4.8 million.

**Common mistakes.**

- Finding the best pair first and then adding a third show. In Example 1 the
  best pair uses every tube and leaves no room.
- Treating a missing show as worth `0` and adding it anyway, which returns the
  value of a duet when no trio exists.
- Storing the answer in a 32-bit integer. It can reach `3 * 10^9`.

## Code (Python)

```python
from typing import List


def best_trio(m: int, tubes: List[int], cheers: List[int]) -> int:
    size = 1 << m
    full = size - 1

    # Loudest show with exactly this mask (0 = no such show).
    single = [0] * size
    for mask, cheer in zip(tubes, cheers):
        if cheer > single[mask]:
            single[mask] = cheer

    # Extend to: loudest show that fits inside this set of tubes.
    for b in range(m):
        bit = 1 << b
        for s in range(size):
            if s & bit and single[s ^ bit] > single[s]:
                single[s] = single[s ^ bit]

    # Best two non-clashing shows that fit inside this set of tubes.
    pair = [0] * size
    for s in range(size):
        best = 0
        t = s
        while t:
            a = single[t]
            b = single[s ^ t]
            if a and b and a + b > best:
                best = a + b
            t = (t - 1) & s
        pair[s] = best

    answer = -1
    for mask, cheer in zip(tubes, cheers):
        others = pair[full ^ mask]
        if others and cheer + others > answer:
            answer = cheer + others
    return answer
```

## Walkthrough (Example 1)

`m = 5`, `full = 11111`.

| Show | Mask    | Cheers | Free tubes | Shows that fit in them | `pair`          | Trio |
|------|---------|--------|------------|------------------------|-----------------|------|
| 0    | `00111` | 10     | `11000`    | 1, 4 (they clash)      | none            | -    |
| 1    | `11000` | 9      | `00111`    | 0, 2, 3                | 9 (shows 2, 3)  | 18   |
| 2    | `00001` | 4      | `11110`    | 1, 3, 4                | 14 (shows 1, 3) | 18   |
| 3    | `00110` | 5      | `11001`    | 1, 2, 4                | 13 (shows 1, 2) | 18   |
| 4    | `01000` | 6      | `10111`    | 0, 2, 3                | 9 (shows 2, 3)  | 15   |

The maximum is `18`.

## Complexity

- **Time:** `O(n + 3^m)`. Filling `single` adds `O(m * 2^m)`, which is smaller.
- **Space:** `O(2^m)` for the two tables.

## Follow-up notes

1. *Exactly `k` shows.* Let `group[j][S]` be the best value of `j` shows that
   fit inside `S`. Then `group[1] = single`, and `group[j][S]` is the maximum of
   `group[j - 1][T] + single[S ^ T]` over the subsets `T` of `S` where both
   values are nonzero. The answer is `group[k][full]`, or `-1` if that is `0`.
   This costs `O(n + k * 3^m)` time.
2. *Two shows, `m = 20`.* The `pair` table is not needed. The best duet
   containing show `i` is `cheers[i] + single[full ^ tubes[i]]`, so the
   `single` table is enough. Filling it takes `m * 2^(m-1)` updates, about 10
   million, for a total of `O(n + m * 2^m)`.

## Verification

This code passes all six self-check cases in the challenge stubs, including the
one with 200,000 shows. It also matched a brute-force checker on 6,000 random
inputs with up to 12 shows and 7 tubes. Both follow-up ideas were checked
against brute force on small random inputs as well.
