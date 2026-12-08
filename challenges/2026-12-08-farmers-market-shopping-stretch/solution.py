from typing import List


def min_walk_distance(positions: List[int], types: List[int], need: List[int]) -> int:
    """Return the minimum number of miles (R - L) of a stretch of road whose
    stalls fill the shopping list `need`, or -1 if no stretch works."""
    # TODO: implement
    return 0


def _run_self_checks() -> None:
    n = 100000
    cases = [
        ("example 1", [1, 3, 4, 8, 10, 11], [0, 1, 0, 2, 1, 2], [1, 1, 1], 5),
        ("example 2: duplicate positions, counts of 2", [0, 2, 2, 5, 6, 9, 12], [1, 0, 1, 1, 0, 0, 1], [2, 2], 4),
        ("example 3: not enough kind-1 stalls", [5, 7, 9], [0, 0, 1], [1, 2], -1),
        ("extra: empty shopping list", [3, 8], [0, 1], [0, 0], 0),
        ("extra: everything at one mile marker", [4, 4, 4], [2, 0, 1], [1, 1, 1], 0),
        ("extra: kind with need 0 is ignored", [0, 10, 20, 21], [2, 0, 1, 0], [1, 1, 0], 1),
        ("extra: 100000 stalls, need every stall", [i * 10 for i in range(n)], [i % 2 for i in range(n)], [n // 2, n // 2], 999990),
        ("extra: 100000 stalls, three kinds cycling", [i * 10000 for i in range(n)], [i % 3 for i in range(n)], [1, 1, 1], 20000),
    ]

    for name, positions, types, need, expected in cases:
        actual = min_walk_distance(list(positions), list(types), list(need))
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
