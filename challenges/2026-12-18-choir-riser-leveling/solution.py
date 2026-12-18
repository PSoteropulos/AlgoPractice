from typing import List


def min_leveling_costs(heights: List[int], k: int) -> List[int]:
    """Return, for every window of k consecutive risers, the minimum total
    cost to level all of them to one common integer height."""
    # TODO: implement
    return []


def _run_self_checks() -> None:
    big = 10**9
    ramp_heights = list(range(1, 100001))
    ramp_expected = [625025000] * 50000
    cases = [
        ("example 1: odd window", [4, 1, 7, 3, 10], 3, [6, 6, 7]),
        ("example 2: pairs", [5, 2, 2, 8], 2, [3, 0, 6]),
        ("example 3: even window with duplicates", [6, 2, 9, 2, 5, 11], 4, [11, 10, 13]),
        ("edge: k = 1 is always free", [3, 8, 1], 1, [0, 0, 0]),
        ("edge: already level", [5, 5, 5, 5], 3, [0, 0]),
        ("edge: answer needs 64 bits", [big, 1, big, 1, big, 1, 1], 7, [2999999997]),
        ("edge: 100000 risers, k = 50001", ramp_heights, 50001, ramp_expected),
    ]

    def show(xs: List[int]) -> str:
        return str(xs) if len(xs) <= 10 else f"<{len(xs)} items>"

    for name, heights, k, expected in cases:
        actual = min_leveling_costs(heights, k)
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={show(expected)} actual={show(actual)}")


if __name__ == "__main__":
    _run_self_checks()
