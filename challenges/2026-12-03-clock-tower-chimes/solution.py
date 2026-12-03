from typing import List


def kth_chime_moment(periods: List[int], k: int) -> int:
    """Return the second at which the k-th chime moment happens, where a
    chime moment is a second divisible by at least one period."""
    # TODO: implement
    return 0


BIG_PRIMES = [
    999999937, 999999929, 999999893, 999999883, 999999797, 999999761,
    999999757, 999999751, 999999739, 999999733, 999999677, 999999667,
]
SMALL_PRIMES = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37]


def _run_self_checks() -> None:
    cases = [
        ("example 1", [4, 6], 5, 16),
        ("example 2", [3, 5, 7], 10, 18),
        ("example 3: duplicate and dominated periods", [6, 2, 4, 2], 4, 8),
        ("edge: single bell, largest possible answer", [1000000000], 1000000000, 1000000000000000000),
        ("edge: 12 huge primes, subset LCMs overflow 64 bits", BIG_PRIMES, 1000000000, 83333316749998487),
        ("edge: first 12 primes, many overlapping subsets", SMALL_PRIMES, 1000000000, 1174703002),
        ("edge: periods share factors pairwise", [10, 15, 6], 1000, 3750),
    ]

    for name, periods, k, expected in cases:
        actual = kth_chime_moment(list(periods), k)
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
