from typing import List


def lazy_susan_spin(want: List[int], reach: List[int]) -> List[int]:
    """Return [r, happy]: the smallest spin that makes the most guests happy,
    and how many guests it makes happy."""
    # TODO: implement
    return []


def _run_self_checks() -> None:
    n = 100000
    shifted_want = [(i + 40000) % n for i in range(n)]
    mixed_reach = [i % 50000 for i in range(n)]

    cases = [
        ("example 1: spins wrap past zero", [1, 2, 3, 0, 3, 4], [0, 1, 0, 1, 0, 2], [5, 4]),
        ("example 2: tie goes to the smaller spin", [0, 0, 2, 2], [0, 0, 0, 0], [0, 2]),
        ("example 3: some guests reach everything", [3, 3, 3, 4, 3], [0, 2, 1, 0, 9], [4, 4]),
        ("edge: single guest", [0], [0], [0, 1]),
        ("edge: reach meets itself across the table", [0, 3, 1, 3], [2, 0, 0, 0], [0, 2]),
        ("edge: 100000 guests, mixed reaches", shifted_want, mixed_reach, [60000, 100000]),
        ("edge: 100000 guests, reach covers the table", [0] * n, [n] * n, [0, 100000]),
    ]

    for name, want, reach, expected in cases:
        actual = lazy_susan_spin(list(want), list(reach))
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
