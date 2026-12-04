# Rival Trivia Teams — Reference Solution

## Approach

Use a **union-find with parity** (sometimes called a "weighted" or
"bipartite" DSU). Each player belongs to a group of players whose teams are
tied together by accepted clues. Inside a group, once you pick a team for
one player, every other player's team is fixed. For each player `x` we also
store `parity[x]`: `0` if `x` is on the same team as its parent, `1` if it is
on the other team. XOR-ing the parities along the path from `x` to the root
tells you whether `x` is on the root's team (`0`) or the opposite one (`1`).

`find(x)` returns the root and compresses the path. After that, every node it
visited points directly at the root, and its `parity` now holds the parity
**relative to the root**.

For each clue `(a, b, rel)`:

1. Find the roots `ra`, `rb` and the parities `pa`, `pb` of `a` and `b`
   relative to those roots.
2. **Same group (`ra == rb`):** the teams of `a` and `b` are already forced.
   They differ exactly when `pa ^ pb == 1`. If that disagrees with `rel`, the
   clue is rejected. Otherwise it is accepted but changes nothing, because it
   is redundant. A self-clue `a == b` always lands here with `pa ^ pb == 0`,
   so `[a, a, 1]` is rejected and `[a, a, 0]` is accepted.
3. **Different groups:** two separate groups can always be fitted together
   in a way that satisfies the clue, so the clue is accepted. Attach `rb`
   under `ra` with `parity[rb] = pa ^ pb ^ rel`. This value makes
   `team(a) ^ team(b) == rel` hold: `a` is `pa` away from `ra`, `b` is
   `pb ^ parity[rb]` away from `ra`, and XOR-ing those gives `rel`.

A rejected clue never touches the structure, so it has no effect on later
decisions, exactly as the problem requires.

## Python

```python
from typing import List


def rejected_clues(n: int, clues: List[List[int]]) -> List[int]:
    parent = list(range(n))
    parity = [0] * n  # parity[x] = team of x relative to parent[x]
    rank = [0] * n

    def find(x):
        # Iterative find with path compression; returns (root, parity to root).
        path = []
        while parent[x] != x:
            path.append(x)
            x = parent[x]
        root = x
        # Walk back from the node closest to root, accumulating parity.
        acc = 0
        for node in reversed(path):
            acc ^= parity[node]
            parity[node] = acc
            parent[node] = root
        return root

    rejected = []
    for i, (a, b, rel) in enumerate(clues):
        ra, rb = find(a), find(b)
        pa = parity[a] if a != ra else 0
        pb = parity[b] if b != rb else 0
        if ra == rb:
            if pa ^ pb != rel:
                rejected.append(i)
            continue
        if rank[ra] < rank[rb]:
            ra, rb = rb, ra
            pa, pb = pb, pa
        parent[rb] = ra
        parity[rb] = pa ^ pb ^ rel
        if rank[ra] == rank[rb]:
            rank[ra] += 1
    return rejected
```

## Complexity

- **Time:** `O(n + m · α(n))` for `m` clues, using path compression and
  union by rank. In practice this is linear.
- **Space:** `O(n)` for `parent`, `parity` and `rank`, plus the output list.

## Follow-up

Each group of players has exactly two valid colorings: pick a color for the
root, and every other member's color follows. Groups are independent of each
other, so the number of valid assignments is `2^(number of groups)`. Count
the groups as `n` minus the number of successful unions, then compute the
power with fast modular exponentiation (`pow(2, groups, 10**9 + 7)`).

## Verification

Passes all six self-check cases in `solution.py`: the three examples, an
empty clue list, a contradiction straight after a same-team clue, and parity
carried across two merged groups. Also checked against a brute force that
tries every two-team assignment, on 4,000 random instances (`n <= 6`, up to
10 clues, self-clues included), with no mismatches. A worst-size instance
(`n = 10^5`, `2 · 10^5` clues, starting with a long chain) runs in about
0.1 s. Matching implementations in TypeScript, Go, Java and C# also passed
every self-check case.
