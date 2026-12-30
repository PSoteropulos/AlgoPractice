from typing import List


def min_sparklers(cheer: List[int]) -> int:
    """Return the minimum total number of sparklers for guests seated around
    a circular table."""
    # TODO: implement
    return 0


def _run_self_checks() -> None:
    n = 100000
    cases = [
        ("example 1: wrap-around neighbor matters", [2, 4, 3, 1], 8),
        ("example 2: everyone ties", [5, 5, 5, 5], 4),
        ("example 3: ties next to climbs", [1, 3, 3, 2, 2, 4], 9),
        ("edge: smallest table", [0, 7, 7], 5),
        ("edge: climb crosses the wrap", [3, 4, 5, 1, 2], 15),
        ("edge: descent crosses the wrap", [2, 1, 5, 4, 3], 15),
        ("edge: 100000-guest climb (needs 64-bit)", [(i + 40000) % n for i in range(n)], 5000050000),
    ]

    for name, cheer, expected in cases:
        actual = min_sparklers(list(cheer))
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
