# Gift Wrap Station — Reference Solution

## Approach

**Dynamic programming with two states.**

When you decide how to pack gift `i`, the only thing that matters about the
past is which setup the counter is in now and how many minutes have been
used. So keep two values after each gift:

- `end_paper`: the fewest minutes to pack all gifts so far with the counter
  now set up for **paper**.
- `end_bag`: the same, with the counter now set up for **bags**.

For the next gift, each state either continues in the same setup or comes
from the other one and pays for a switch:

```
new_paper = min(end_paper, end_bag + switch_time) + paper[i]
new_bag   = min(end_bag, end_paper + switch_time) + bag[i]
```

**Starting values.** Before any gift, the counter is set up for paper, so
`end_paper = 0`. Having it set up for bags costs one switch, so
`end_bag = switch_time`.

**Answer.** The final setup does not matter, so return
`min(end_paper, end_bag)`.

**The traps.**

- *Choosing greedily.* Picking the faster method for each gift ignores the
  switches (Example 2). Switching only when one gift saves more than
  `switchTime` misses savings that build up over several gifts (Example 3).
- *Starting both states at 0.* That gives a free switch before gift 0.
- *Updating in place.* `new_bag` needs the **old** `end_paper`. Compute both
  new values before overwriting either one.

## Code (Python)

```python
from typing import List


def min_packing_time(paper: List[int], bag: List[int], switch_time: int) -> int:
    end_paper, end_bag = 0, switch_time

    for p, b in zip(paper, bag):
        end_paper, end_bag = (
            min(end_paper, end_bag + switch_time) + p,
            min(end_bag, end_paper + switch_time) + b,
        )

    return min(end_paper, end_bag)
```

## Complexity

- **Time:** `O(n)`. Each gift takes constant work.
- **Space:** `O(1)` extra. Only two running values are kept.

Paper throughout never takes more than `10^5 * 10^4 = 10^9` minutes, and the
two states never differ by more than `switchTime + 10^4`, so 32-bit integers
are enough.

## Follow-up notes

1. *Recovering the plan.* For each gift and each state, record which state
   the minimum came from. Start from the cheaper final state and walk
   backwards through these choices, then reverse the letters. This takes
   `O(n)` extra space.
2. *`k` methods.* Keep one value per method. The best way into method `m` is
   either to stay in `m` or to come from the cheapest state overall and pay
   `switchTime`. Compute that overall minimum once per gift, and each of the
   `k` updates takes `O(1)`, for `O(n * k)` in total. If the cheapest state
   is `m` itself, staying is at least as good, so the extra option does no
   harm.
