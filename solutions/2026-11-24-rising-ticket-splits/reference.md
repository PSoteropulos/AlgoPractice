# Rising Ticket Splits — Reference Solution

## Approach

This is a classic "cut the string" backtracking search. Walk the string from
left to right; at each position `start`, try every possible next piece
`s[start:end]` (shortest first), and recurse on the rest of the string.

A piece is only kept if it is legal **right now**, which prunes the search
early instead of checking whole splits at the end:

- **Leading zeros:** if `s[start] == '0'`, the only legal piece is the single
  character `"0"`. As soon as the piece would be longer, `break` — every
  longer piece also starts with `0`.
- **Strictly increasing:** the piece's value must be greater than the previous
  piece's value. If it is not, `continue` to the next, longer piece. Do not
  `break`: a longer piece is a larger number and may work (see `"11111"`,
  where `"1"` after `"1"` fails but `"1111"` works).

When `start` reaches the end of the string, the current pieces are a complete
split. Record it only if there are **at least two** pieces, so the whole
string on its own never counts.

**Why the output is already in the required order:** at every level the
next piece is tried shortest first. So results are produced ordered by
first-piece length, then second-piece length, and so on. That is exactly the
order the problem asks for, so no sort is needed.

```python
from typing import List


def rising_splits(s: str) -> List[List[str]]:
    n = len(s)
    out: List[List[str]] = []
    cur: List[str] = []

    def dfs(start: int, prev: int) -> None:
        if start == n:
            if len(cur) >= 2:
                out.append(cur.copy())
            return
        for end in range(start + 1, n + 1):
            if s[start] == "0" and end - start > 1:
                break                      # "0x..." is never a valid piece
            value = int(s[start:end])
            if value <= prev:
                continue                   # too small; a longer piece may work
            cur.append(s[start:end])
            dfs(end, value)
            cur.pop()                      # undo the choice (backtrack)

    dfs(0, -1)                             # -1 lets any first piece (even 0) through
    return out
```

Using `-1` as the starting "previous value" means the first piece is always
accepted, including `"0"` (see the `"01"` case).

## Complexity

- **Time:** `O(2^(n-1) · n)` in the worst case. There are `n - 1` gaps between
  characters and each one is either cut or not, so there are at most
  `2^(n-1)` splits. Building each piece and copying each finished split costs
  `O(n)`. With `n <= 15` that is at most about 16k splits. In practice the
  increasing-value and leading-zero checks prune most branches.
- **Space:** `O(n)` for the recursion and the current split, not counting the
  output. The output itself can hold up to `O(2^(n-1))` splits of up to `n`
  characters each.

## Follow-up: comparing as strings

Without leading zeros, digit string `a` is a smaller number than `b` exactly
when `len(a) < len(b)`, or the lengths are equal and `a < b` as text. Pass the
previous piece as a string and use that comparison instead of `int(...)`.
The search is unchanged and works for strings of any length, with no risk of
overflow.

## Verified

This solution passes all 7 self-check cases in `solution.py`. It also matched
a brute-force checker on 3,000 random digit strings of length 1–12. The
checker tries every subset of cut positions, filters, and sorts by piece
lengths.
