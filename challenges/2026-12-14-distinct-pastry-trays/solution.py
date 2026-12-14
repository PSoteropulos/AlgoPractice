from typing import List


def min_pastries_removed(counts: List[int]) -> int:
    """Return the minimum number of pastries to take off so that no two
    non-empty trays hold the same number of pastries."""
    # TODO: implement
    return 0


def _run_self_checks() -> None:
    cases = [
        ("example 1: three equal trays", [3, 3, 3], 3),
        ("example 2: two pairs of duplicates", [5, 2, 5, 7, 2], 2),
        ("example 3: one tray must be emptied", [4, 4, 1, 1], 2),
        ("edge: single tray", [1], 0),
        ("edge: all ones collapse to one tray", [1, 1, 1, 1, 1], 4),
        ("edge: already distinct", [9, 1, 4, 7], 0),
        ("edge: long cascade", [6, 5, 5, 5, 5, 5, 5], 15),
        ("edge: 100000 trays of 10^9 (needs 64-bit)", [10**9] * 100000, 4999950000),
    ]

    for name, counts, expected in cases:
        actual = min_pastries_removed(list(counts))
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
