from typing import List


def min_lighting_cost(n: int, lights: List[List[int]]) -> int:
    """Return the minimum total cost of floodlights that light every stall
    0..n-1, or -1 if that is impossible."""
    # TODO: implement
    return 0


def _run_self_checks() -> None:
    big = 100000
    singles_plus_wide = [[i, i, 1] for i in range(big)] + [[0, big - 1, 10**9]]
    pricey_singles = [[i, i, 10**9] for i in range(big)]
    pairs_plus_wide = [[i, min(i + 1, big - 1), 1] for i in range(big)] + [[0, big - 1, 60000]]
    cases = [
        ("example 1", 7, [[0, 3, 5], [4, 6, 5], [0, 1, 2], [2, 5, 4], [6, 6, 1], [1, 4, 3]], 7),
        ("example 2: stall 2 never lit", 5, [[0, 1, 3], [3, 4, 2], [1, 1, 1]], -1),
        ("example 3: overlap is cheapest", 4, [[0, 2, 3], [1, 3, 3], [0, 1, 4], [2, 3, 4], [3, 3, 5]], 6),
        ("extra: single stall, pick cheaper duplicate", 1, [[0, 0, 7], [0, 0, 3]], 3),
        ("extra: stall 0 never lit", 3, [[1, 2, 1]], -1),
        ("extra: 100000 cheap singles beat one wide light", big, singles_plus_wide, 100000),
        ("extra: 100000 singles at 10^9 each (64-bit total)", big, pricey_singles, 10**14),
        ("extra: 100000 overlapping pairs vs one wide light", big, pairs_plus_wide, 50000),
    ]

    for name, n, lights, expected in cases:
        actual = min_lighting_cost(n, [list(l) for l in lights])
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
