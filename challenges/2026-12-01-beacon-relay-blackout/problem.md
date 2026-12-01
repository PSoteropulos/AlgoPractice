# Beacon Relay Blackout

**Difficulty:** Easy
**Topic:** Graphs (multi-source BFS)

## Description

A ridge line has `n` signal beacons numbered `0` to `n - 1`. Some pairs of
beacons can see each other; these sight lines are given in `edges`, where
`edges[i] = [u, v]` means beacon `u` and beacon `v` can see each other (in both
directions).

At minute `0`, every beacon listed in `sparks` is lit at the same moment.
After that, the fire spreads one step per minute: if a beacon is lit at minute
`t`, then every beacon it can see that is not lit yet catches fire at minute
`t + 1`.

Some beacons are listed in `damp`. A damp beacon **never** lights, so it also
never passes the signal on to anyone else.

Once the spreading stops, return an array `[lastMinute, darkCount]`:

- `lastMinute` is the minute at which the **last** beacon to catch fire was
  lit. If only the `sparks` beacons ever light, this is `0`.
- `darkCount` is how many beacons are **never** lit (damp beacons count, and
  so do beacons that simply cannot be reached).

## Examples

**Example 1**

```
Input:  n = 6, edges = [[0,1],[1,2],[2,3],[3,4],[1,5]], sparks = [0], damp = []
Output: [4, 0]
```
Explanation: beacon `0` is lit at minute 0, beacon `1` at minute 1, beacons
`2` and `5` at minute 2, beacon `3` at minute 3, and beacon `4` at minute 4.
Every beacon lights, so `darkCount = 0`.

**Example 2**

```
Input:  n = 7, edges = [[0,1],[1,2],[2,3],[3,4],[4,5],[5,6]], sparks = [0,6], damp = [3]
Output: [2, 1]
```
Explanation: the fire starts at both ends of the chain. Beacons `1` and `5`
light at minute 1, beacons `2` and `4` at minute 2. Beacon `3` is damp, so it
stays dark. The last beacon lights at minute 2 and one beacon stays dark.

**Example 3**

```
Input:  n = 5, edges = [[0,1],[2,3]], sparks = [4], damp = [1]
Output: [0, 4]
```
Explanation: beacon `4` cannot see any other beacon, so nothing new ever
lights. The last lighting happens at minute 0, and beacons `0`, `1`, `2`, `3`
stay dark.

## Constraints

- `1 <= n <= 10^5`
- `0 <= edges.length <= 2 * 10^5`
- `edges[i].length == 2`, `0 <= u, v < n`, `u != v`
- No sight line appears twice.
- `1 <= sparks.length <= n`
- `0 <= damp.length <= n - sparks.length`
- All values in `sparks` are distinct, all values in `damp` are distinct, and
  no beacon appears in both lists.

## Follow-up

Instead of being permanently dark, each damp beacon `d` needs to be reached by
fire from **two different** lit neighbours before it lights (it then lights one
minute after the second one reaches it). How would you change your approach,
and does the answer still come out of a single BFS pass?
