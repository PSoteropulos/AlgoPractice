# Reference: Beacon Relay Blackout

## Approach

The fire spreads exactly like a **breadth-first search** where every spark
beacon is a starting point at distance `0`. A beacon is lit at minute `t`
exactly when its shortest path (in sight lines) to the nearest spark is `t`,
and that path never passes through a damp beacon. That is a **multi-source
BFS** on the graph with the damp beacons taken out.

1. Build an adjacency list from `edges`.
2. Keep a `time` array: `-1` means "not lit yet", and damp beacons are marked
   `-2` so the BFS never enters them.
3. Put every spark into the queue at once with `time = 0`.
4. Pop beacons in BFS order. Each lit neighbour that is still `-1` gets
   `time[u] + 1` and joins the queue.

BFS removes beacons from the queue in order of their minute, so the last
beacon removed has the largest minute, which is `lastMinute`. Every beacon that
lights goes into the queue exactly once, so `darkCount = n - (beacons that
ever entered the queue)`.

Seeding all sparks together matters: running a separate BFS from each spark
and taking the minimum would be correct but costs `O(k · (n + m))`.

## Code (Python)

```python
from collections import deque
from typing import List


def beacon_blackout(n: int, edges: List[List[int]], sparks: List[int], damp: List[int]) -> List[int]:
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)

    UNLIT, BLOCKED = -1, -2
    time = [UNLIT] * n
    for d in damp:
        time[d] = BLOCKED

    queue = deque()
    for s in sparks:
        time[s] = 0
        queue.append(s)

    last_minute = 0
    lit = 0
    while queue:
        u = queue.popleft()
        lit += 1
        last_minute = time[u]          # non-decreasing in BFS order
        for v in adj[u]:
            if time[v] == UNLIT:
                time[v] = time[u] + 1
                queue.append(v)

    return [last_minute, n - lit]
```

## Complexity

- **Time:** `O(n + m)`, where `m = edges.length`. Each beacon is queued at most
  once and each sight line is checked twice, once from each end.
- **Space:** `O(n + m)` for the adjacency list, the `time` array and the queue.

## Follow-up notes

If a damp beacon lights after being reached by two different neighbours, the
lighting time of `d` is `(second smallest neighbour time) + 1`. Plain BFS is no
longer enough because that time is not "first arrival + 1". BFS also relies on
every edge costing the same. Use Dijkstra instead: keep a hit counter for each
damp beacon, and push it into the priority queue only when its counter reaches
2. Because beacons leave the priority queue in time order, the second hit is
always the second-smallest time.
