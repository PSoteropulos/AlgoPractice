from typing import List


def shovel_split(snow: List[int], ana_speed: int, ben_speed: int) -> List[int]:
    """Return [ana_count, ben_count]: how many segments each neighbor shovels
    when Ana works from the west end and Ben from the east end."""
    # TODO: implement
    return [0, 0]


def _run_self_checks() -> None:
    big = [10000] * 100000
    cases = [
        ("example 1: equal speeds", [2, 4, 1, 3, 2], 1, 1, [2, 3]),
        ("example 2: Ben twice as fast", [3, 3, 3, 3, 3, 3], 1, 2, [2, 4]),
        ("example 3: last segment tie goes to Ana", [1, 2, 1], 1, 1, [2, 1]),
        ("edge: single segment", [5], 3, 7, [1, 0]),
        ("edge: tie in the middle, then more work", [1] * 10 + [10], 1, 2, [7, 4]),
        ("edge: exact tie that floats get wrong", [1, 1, 1, 1, 3], 10, 10, [4, 1]),
        ("edge: 100000 segments, needs 64-bit compare", big, 100, 99, [50251, 49749]),
    ]

    for name, snow, a, b, expected in cases:
        actual = shovel_split(list(snow), a, b)
        status = "PASS" if list(actual) == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
