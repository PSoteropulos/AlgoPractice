# Snow Day Phone Tree

**Difficulty:** Easy
**Topic:** Trees (Top-Down Traversal)

## Description

When school is cancelled for snow, the news spreads by phone. The `n`
families are numbered `0` to `n - 1`. Family `0` learns the news first, at
minute `0`. Every other family is called by exactly one family: `callerOf[i]`
is the family that calls family `i`. Family `0` is called by nobody, so
`callerOf[0] = -1`.

The calls follow these rules:

- Every call takes exactly **one minute**. The family being called knows the
  news at the end of that minute.
- A family makes its calls **one at a time**, in **increasing order of family
  number**.
- A family starts its first call as soon as it knows the news, and never
  pauses between calls.
- Different families can be on the phone at the same time.

So if a family learns the news at minute `t`, the first family on its list
knows at minute `t + 1`, the second at minute `t + 2`, and so on.

Return the minute at which the **last** family learns the news.

## Examples

### Example 1

**Input:** `callerOf = [-1, 0, 0, 0, 0, 1, 5]`

**Output:** `4`

**Explanation:** The minute each family learns the news is in parentheses:

```
                0(0)
        /     /     \     \
     1(1)  2(2)    3(3)  4(4)
      |
     5(2)
      |
     6(3)
```

Family `0` needs four minutes to get through its list, so family `4` is the
last to know. Family `6` is deepest in the tree, but it knows a minute
earlier.

### Example 2

**Input:** `callerOf = [-1, 4, 0, 2, 2, 0, 4]`

**Output:** `5`

**Explanation:**

| Family | Calls, in order    | Minutes they learn the news |
|--------|--------------------|-----------------------------|
| `0`    | `2`, then `5`      | `1` and `2`                 |
| `2`    | `3`, then `4`      | `2` and `3`                 |
| `4`    | `1`, then `6`      | `4` and `5`                 |

Family `6` is the last to know, at minute `5`. Notice that family `1` is
called by family `4`: a caller may have a larger number than the family it
calls.

### Example 3

**Input:** `callerOf = [-1]`

**Output:** `0`

**Explanation:** There is only family `0`, which knows from the start.

## Constraints

- `1 <= n <= 10^5`, where `n == callerOf.length`
- `callerOf[0] == -1`
- `0 <= callerOf[i] < n` and `callerOf[i] != i` for every `i >= 1`
- Following callers upward from any family always leads to family `0`, so the
  families form a single tree.
- The tree may be one long chain, so deep recursion can overflow the call
  stack in some languages.

## Follow-up

Suppose each family may choose the **order** in which it makes its calls. Who
calls whom stays the same. What is the earliest minute by which every family
can know the news? (For Example 2 the answer drops from `5` to `4`.)
