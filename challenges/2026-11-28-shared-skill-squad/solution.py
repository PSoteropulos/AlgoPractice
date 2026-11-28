from typing import List


def max_shared_mask(skills: List[int], k: int) -> int:
    """Return the largest bitwise AND over any choice of exactly k different robots."""
    # TODO: implement
    return -1


if __name__ == "__main__":
    tests = [
        ("example 1", [12, 13, 7, 15, 4], 2, 13),
        ("example 2", [6, 5, 3, 7], 3, 4),
        ("example 3", [8, 7, 7, 1], 2, 7),
        ("extra: all zeros", [0, 0, 0], 2, 0),
        ("extra: k equals n", [7, 14, 28], 3, 4),
        ("extra: large values", [1000000000, 999999999, 1000000000], 2, 1000000000),
        ("extra: single robot", [5], 1, 5),
    ]
    for name, skills, k, expected in tests:
        got = max_shared_mask(list(skills), k)
        print(f"{'PASS' if got == expected else 'FAIL'} {name}: expected={expected} got={got}")
