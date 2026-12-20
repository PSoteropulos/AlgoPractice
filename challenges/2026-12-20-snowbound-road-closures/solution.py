from typing import List


def largest_cluster_after_closures(n: int, roads: List[List[int]], closures: List[int]) -> List[int]:
    """Return answer where answer[k] is the size of the largest cluster of
    towns right after the first k + 1 road closures."""
    # TODO: implement
    return []


def _run_self_checks() -> None:
    big_n = 100000
    path_roads = [[i, i + 1] for i in range(big_n - 1)]
    path_closures = list(range(big_n - 1))
    path_expected = [big_n - 1 - k for k in range(big_n - 1)]

    cases = [
        ("example 1: closing a cycle road splits nothing",
         5, [[0, 1], [1, 2], [2, 3], [3, 4], [1, 3]], [2, 0, 3], [5, 4, 3]),
        ("example 2: duplicate roads",
         6, [[0, 1], [2, 3], [3, 4], [1, 2], [0, 1], [4, 5]], [3, 0, 4, 2], [4, 4, 4, 2]),
        ("example 3: everything closes",
         4, [[0, 1], [2, 3]], [1, 0], [2, 1]),
        ("edge: single town, no roads", 1, [], [], []),
        ("edge: no closures", 3, [[0, 1], [1, 2]], [], []),
        ("edge: 100000-town chain closed west to east",
         big_n, path_roads, path_closures, path_expected),
    ]

    for name, n, roads, closures, expected in cases:
        actual = largest_cluster_after_closures(n, [list(r) for r in roads], list(closures))
        ok = list(actual) == expected
        status = "PASS" if ok else "FAIL"
        if len(expected) > 20:
            print(f"[{status}] {name}: expected length={len(expected)} actual length={len(actual)}")
        else:
            print(f"[{status}] {name}: expected={expected} actual={list(actual)}")


if __name__ == "__main__":
    _run_self_checks()
