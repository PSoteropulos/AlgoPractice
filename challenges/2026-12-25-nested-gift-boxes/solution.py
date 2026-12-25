from typing import List


def count_overstuffed(log: List[int]) -> int:
    """Return how many boxes have contents weighing strictly more than
    the box itself."""
    # TODO: implement
    return -1


def _run_self_checks() -> None:
    deep = [1] * 50000 + [0] * 50000
    heavy = [10000] + [-10000] * 99998 + [0]
    cases = [
        ("example 1: inner box weight counts", [10, -3, 4, -6, 0, 0], 2),
        ("example 2: ties and separate boxes", [5, -5, 0, 9, 3, 0, 2, -4, 0, 0], 1),
        ("example 3: gift added after inner boxes", [7, 1, 1, 1, 0, 0, 0, -5, 0], 2),
        ("edge: single empty box", [4, 0], 0),
        ("edge: gifts before and after an inner box", [6, -2, 3, -1, 0, -1, 0], 1),
        ("edge: 50000 nested boxes", deep, 49998),
        ("edge: 99998 heavy gifts in one box", heavy, 1),
    ]

    for name, log, expected in cases:
        actual = count_overstuffed(list(log))
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
