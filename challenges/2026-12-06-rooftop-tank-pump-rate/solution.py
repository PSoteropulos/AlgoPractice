from typing import List


def min_pump_rate(capacity: int, initial: int, demand: List[int]) -> int:
    """Return the smallest whole-number pump rate that keeps the tank from
    running dry for the whole day, or -1 if no rate works."""
    # TODO: implement
    return 0


def _run_self_checks() -> None:
    n = 100000
    cases = [
        ("example 1", 10, 2, [5, 3, 8, 2], 5),
        ("example 2: spill forces a higher rate", 8, 0, [0, 0, 0, 7, 7], 6),
        ("example 3: one hour exceeds capacity", 5, 5, [1, 6], -1),
        ("extra: initial water is enough, rate 0", 10, 9, [3, 0, 4, 2], 0),
        ("extra: single hour, nothing used", 1, 0, [0], 0),
        ("extra: 100000 hours alternating 0 and 10, capacity 10", 10, 0, [0, 10] * (n // 2), 5),
        ("extra: 100000 hours, large values", 10**9, 10**9, [10**9, 0] * (n // 2), 500000000),
        ("extra: 100000 hours each needing a full tank", 10**9, 0, [10**9] * n, 10**9),
    ]

    for name, capacity, initial, demand, expected in cases:
        actual = min_pump_rate(capacity, initial, list(demand))
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
