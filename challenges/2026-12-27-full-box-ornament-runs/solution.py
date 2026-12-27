from typing import List


def count_clean_runs(designs: List[int], k: int) -> int:
    """Return the number of non-empty contiguous runs in which every design
    present appears a multiple of k times."""
    # TODO: implement
    return -1


def _run_self_checks() -> None:
    n = 200000
    half = n // 2

    cases = [
        ("example 1", [4, 4, 7, 7, 4, 4], 2, 7),
        ("example 2", [1, 2, 1, 2, 2, 1, 1], 3, 2),
        ("example 3: one design never fills a box", [6, 1, 6, 1, 6], 3, 0),
        ("edge: k = 1, every run is clean", [9, 1000000000, 9], 1, 6),
        ("edge: 1 ^ 2 ^ 3 == 0 but nothing pairs up", [1, 2, 3], 2, 0),
        ("large: one design, answer above 32 bits", [5] * n, 2, 10000000000),
        ("large: 100000 designs, each twice", [i % half + 1 for i in range(n)], 2, 1),
    ]

    for name, designs, k, expected in cases:
        actual = count_clean_runs(list(designs), k)
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
