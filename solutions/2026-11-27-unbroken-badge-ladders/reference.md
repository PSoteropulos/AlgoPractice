# Reference: Unbroken Badge Ladders

## Approach

Insert every code into a **trie** and mark the node where each code ends. Mark
the same node again for a duplicate code, so each distinct code still has
exactly one marked node.

A code is unbroken exactly when **every node on its root-to-end path is
marked**. Each node on that path is one of the code's prefixes, from length 1
up to the full code. So walk the trie from the root, but step only into
children that are marked. Each marked node reached this way is a distinct
unbroken code. When a node is not marked, none of the codes below it can be
unbroken, so that whole subtree is skipped.

An explicit stack keeps the walk iterative. This is not needed here because
codes are at most 30 letters long, but it carries over to the follow-up.

```python
from typing import List


def count_unbroken_codes(codes: List[str]) -> int:
    root = {}
    for code in codes:
        node = root
        for ch in code:
            node = node.setdefault(ch, {})
        node["$"] = True          # end-of-code marker

    count = 0
    stack = [root]
    while stack:
        node = stack.pop()
        for key, child in node.items():
            if key != "$" and child.get("$"):
                count += 1
                stack.append(child)
    return count
```

## Complexity

- **Time:** `O(L)`, where `L` is the total number of characters across all
  codes. Each character is inserted once, and each trie node is visited at
  most once.
- **Space:** `O(L)` for the trie.

## Alternative

Put the codes in a hash set and check every prefix of every distinct code.
That costs `O(sum of len(c)^2)` because each prefix slice is hashed. It is
fine for these limits, but the trie version checks each shared prefix only
once.
