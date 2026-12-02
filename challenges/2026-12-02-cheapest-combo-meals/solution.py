from typing import List


def cheapest_combos(mains: List[int], sides: List[int], k: int) -> List[int]:
    """Return the prices of the k cheapest (main, side) combos in
    non-decreasing order, or of every combo if there are fewer than k."""
    # TODO: implement
    return []


def _run_self_checks() -> None:
    cases = [
        ("example 1", [3, 8, 12], [2, 4, 9], 4, [5, 7, 10, 12]),
        ("example 2: duplicate main prices are separate combos", [5, 1, 1], [2, 6], 3, [3, 3, 7]),
        ("example 3: k exceeds number of combos", [10], [4, 1], 5, [11, 14]),
        ("edge: one main, one side, k = 1", [7], [7], 1, [14]),
        ("edge: every price equal, k = all combos", [2, 2], [3, 3, 3], 6, [5, 5, 5, 5, 5, 5]),
        ("edge: cheap main dominates the first picks", [100, 1], [5, 3, 1, 4, 2], 6, [2, 3, 4, 5, 6, 101]),
    ]

    for name, mains, sides, k, expected in cases:
        actual = cheapest_combos(list(mains), list(sides), k)
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
