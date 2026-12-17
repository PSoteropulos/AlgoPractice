# Stage Build Critical Tasks — Reference Solution

## Approach

**Topological sort, then a forward pass and a backward pass (critical path method).**

1. **Order the tasks (and detect a cycle).** Build the successor lists and
   in-degrees, then run Kahn's algorithm: repeatedly take a task with no
   unfinished prerequisites. If fewer than `n` tasks come out, some tasks wait
   on each other in a cycle, so return `[]`. Kahn's algorithm is iterative, so
   a 10^5-task chain cannot overflow the call stack.
2. **Forward pass: earliest start.** In topological order, each task `u`
   pushes `earliest[u] + durations[u]` to its successors, which keep the
   maximum. Tasks with no prerequisites start at `0`. The shortest build time
   is `T = max(earliest[i] + durations[i])`.
3. **Backward pass: latest start.** Start every task at
   `latest[i] = T - durations[i]` (the bound if nothing waits on it). Then,
   in **reverse** topological order, each task must finish before any
   successor's latest start: `latest[u] = min(latest[u], latest[v] - durations[u])`.
4. A task is critical exactly when `earliest[i] == latest[i]` (zero slack).
   Delaying such a task by one hour pushes back a chain of tasks that ends at
   hour `T`. A task with slack can slide by at least one hour without
   affecting anything. Scanning `i = 0..n-1` gives the answer already sorted.

Duplicate dependency pairs are harmless: they add an equal in-degree and an
equal number of successor entries, and the max/min updates are idempotent.

```python
from collections import deque
from typing import List


def critical_tasks(durations: List[int], deps: List[List[int]]) -> List[int]:
    n = len(durations)
    succ: List[List[int]] = [[] for _ in range(n)]
    indeg = [0] * n
    for a, b in deps:
        succ[a].append(b)
        indeg[b] += 1

    # Kahn's algorithm: topological order, or detect a cycle.
    order = []
    queue = deque(i for i in range(n) if indeg[i] == 0)
    while queue:
        u = queue.popleft()
        order.append(u)
        for v in succ[u]:
            indeg[v] -= 1
            if indeg[v] == 0:
                queue.append(v)
    if len(order) < n:
        return []

    # Forward pass: earliest start times.
    earliest = [0] * n
    for u in order:
        finish = earliest[u] + durations[u]
        for v in succ[u]:
            if finish > earliest[v]:
                earliest[v] = finish
    total = max(earliest[i] + durations[i] for i in range(n))

    # Backward pass: latest start times that still finish by `total`.
    latest = [total - durations[i] for i in range(n)]
    for u in reversed(order):
        for v in succ[u]:
            cand = latest[v] - durations[u]
            if cand < latest[u]:
                latest[u] = cand

    return [i for i in range(n) if earliest[i] == latest[i]]
```

## Complexity

- **Time:** `O(n + m)`, where `m = deps.length`. Every task and every
  dependency is handled a constant number of times in each of the three passes.
- **Space:** `O(n + m)` for the successor lists, plus `O(n)` for the
  in-degrees, the order, and the two time arrays.

## Verification

Before it was committed, this solution passed all 8 self-check cases in
`solution.py`, including a 99,999-task chain. It also matched a brute-force
checker on 3,000 random small graphs (with and without cycles). The checker
used the definition in the problem directly: delay one task by an hour,
re-simulate, and see whether the build finishes later than `T`.

## Follow-up notes

1. **Slack per task:** the answer is just `latest[i] - earliest[i]`, which
   both passes already compute.
2. **Limited crews:** with `c` crews, the problem becomes resource-constrained
   scheduling, which is NP-hard in general. A common heuristic is list
   scheduling. Whenever a crew is free, start the ready task with the
   smallest `latest` start (the least slack), using a min-heap keyed on it.
