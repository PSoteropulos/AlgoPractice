from typing import List


def total_swing(readings: List[int]) -> int:
    """Return the sum, over every non-empty contiguous window of `readings`,
    of (max of the window - min of the window)."""
    # TODO: implement
    return 0


def _run_self_checks() -> None:
    n = 100000
    sawtooth = [0 if i % 2 == 0 else 10000 for i in range(n)]
    ramps = [i % 10001 for i in range(n)]

    cases = [
        ("example 1", [3, 1, 4], 8),
        ("example 2: repeated readings", [9, 7, 7, 3], 18),
        ("example 3: all equal", [5, 5, 5], 0),
        ("extra: single reading", [42], 0),
        ("extra: strictly increasing", [1, 2, 3, 4, 5], 20),
        ("extra: alternating with ties", [6, 1, 6, 1, 6], 50),
        ("extra: 100000 readings, 0/10000 sawtooth", sawtooth, 49999500000000),
        ("extra: 100000 readings, repeating ramps", ramps, 46666666649880),
    ]

    for name, readings, expected in cases:
        actual = total_swing(list(readings))
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
