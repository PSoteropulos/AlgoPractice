# Sidewalk Shovel Meetup — Reference Solution

## Approach

**Two pointers from opposite ends, plus exact time comparison.**

Ana always takes the westernmost unstarted segment and Ben the easternmost.
The unstarted segments are therefore always one contiguous block
`snow[i..j]`. Keep `i` (Ana's next segment) and `j` (Ben's next segment).

The only question at each step is: **who becomes free next?** That person
takes the segment at their end of the block.

- Let `anaSnow` be the total snow Ana has taken so far. She becomes free at
  minute `anaSnow / anaSpeed`. In the same way, Ben becomes free at minute
  `benSnow / benSpeed`.
- Ana is free no later than Ben exactly when
  `anaSnow / anaSpeed <= benSnow / benSpeed`. Both speeds are positive, so
  you can cross-multiply and compare integers:
  `anaSnow * benSpeed <= benSnow * anaSpeed`.
- If that holds, Ana takes `snow[i]` and `i` moves right. Otherwise Ben
  takes `snow[j]` and `j` moves left.
- Stop when `i > j`. Ana took the `i` segments to the west, so the answer is
  `[i, n - i]`.

**Why ties work.** Using `<=` sends a tie to Ana.

- If only one segment is left, rule 3 says Ana should get it, and she does.
- If two or more segments are left, both neighbors start a segment at that
  moment. Ana goes first and takes `snow[i]`. Her finish time is now strictly
  later, because `snow[i] >= 1`, so the next step gives Ben `snow[j]`. That
  is exactly what the rules say.

**The traps.**

- *Floating point.* Computing `anaSnow / anaSpeed` as a float can make two
  equal times look different (for example `1/3 + 1/3 + 1/3` versus `1`).
  Then a tie goes to the wrong neighbor.
- *Overflow.* `anaSnow` can reach `10^9`, and multiplying by a speed of up
  to `100` gives about `10^11`. Use 64-bit integers (`long` in C# and Java,
  `int64` in Go). In TypeScript, a `number` holds integers exactly up to
  `2^53`, so it is safe.

## Code (Python)

```python
from typing import List


def shovel_split(snow: List[int], ana_speed: int, ben_speed: int) -> List[int]:
    i, j = 0, len(snow) - 1
    ana_snow = ben_snow = 0  # total snow each neighbor has taken so far

    while i <= j:
        # Ana is free no later than Ben  <=>  ana_snow/ana_speed <= ben_snow/ben_speed
        if ana_snow * ben_speed <= ben_snow * ana_speed:
            ana_snow += snow[i]
            i += 1
        else:
            ben_snow += snow[j]
            j -= 1

    return [i, len(snow) - i]
```

## Complexity

- **Time:** `O(n)`. Each segment is assigned exactly once.
- **Space:** `O(1)` extra. Only two indices and two running totals are used.

## Follow-up notes

1. *Time the sidewalk is clear.* After the loop, Ana is done at
   `ana_snow / ana_speed` and Ben at `ben_snow / ben_speed`. Compare them by
   cross-multiplying, take the larger, and divide the numerator and
   denominator by their `gcd`.
2. *Walking time.* Walking to the next adjacent segment always costs one
   minute, so add it to the free-time totals. The rule is still "whoever is
   free first takes their end", so the two pointers still work. Each
   neighbor's time is now `snow / speed + walked`, so keep it as a fraction
   `(anaSnow + anaSpeed * walked) / anaSpeed` and compare by
   cross-multiplying as before.
