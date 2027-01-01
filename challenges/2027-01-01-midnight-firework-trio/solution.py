from typing import List


def best_trio(m: int, tubes: List[int], cheers: List[int]) -> int:
    """Return the largest total cheers of three different shows, no two of
    which share a bit in their tube masks, or -1 if there is no such trio."""
    # TODO: implement
    return 0


def _run_self_checks() -> None:
    n = 200000
    # Every show but the last two uses tube 0, so any trio must include both of them.
    big_tubes = [(2 * i + 1) % 16384 for i in range(n - 2)] + [4096, 8192]
    big_cheers = [i + 1 for i in range(n - 2)] + [1000000000, 1000000000]

    cases = [
        ("example 1", 5, [7, 24, 1, 6, 8], [10, 9, 4, 5, 6], 18),
        ("example 2: only duets fit", 4, [3, 5, 6, 8], [10, 20, 30, 40], -1),
        ("example 3: identical masks clash", 6, [1, 2, 2, 4, 56], [5, 8, 8, 1, 3], 16),
        ("edge: fewer than three shows", 2, [1, 2], [5, 6], -1),
        ("edge: m = 14, answer above 32 bits", 14, [16383, 1, 8192, 8190], [1000000000, 1000000000, 1000000000, 1000000000], 3000000000),
        ("large: 200000 shows, m = 14", 14, big_tubes, big_cheers, 2000198656),
    ]

    for name, m, tubes, cheers, expected in cases:
        actual = best_trio(m, list(tubes), list(cheers))
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
