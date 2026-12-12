from typing import List


def min_district_gap(loads: List[int], edges: List[List[int]]) -> int:
    """Return the smallest absolute difference between the two district
    loads obtainable by removing exactly one link from the tree."""
    # TODO: implement
    return -1


def _run_self_checks() -> None:
    chain_n = 99999
    chain_loads = [1] * chain_n
    chain_edges = [[i, i + 1] for i in range(chain_n - 1)]

    cases = [
        ("example 1", [5, 3, 8, 2, 6, 4], [[0, 1], [0, 2], [1, 3], [1, 4], [2, 5]], 4),
        ("example 2", [7, 7], [[1, 0]], 0),
        ("example 3: unsplittable hub", [1, 10, 1, 1], [[1, 0], [1, 2], [1, 3]], 11),
        ("edge: all zero loads", [0, 0, 0], [[0, 1], [1, 2]], 0),
        ("edge: heavy end, edges reversed and shuffled", [10, 1, 1, 1, 1], [[4, 3], [2, 3], [1, 2], [0, 1]], 6),
        ("edge: long odd chain", chain_loads, chain_edges, 1),
    ]

    for name, loads, edges, expected in cases:
        actual = min_district_gap(list(loads), [list(e) for e in edges])
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
