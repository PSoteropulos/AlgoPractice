from typing import List


def min_trim_length(songs: List[int], cap: int) -> int:
    """Return the minimum length of one contiguous block to cut so that no
    artist appears more than cap times in what remains (see problem.md)."""
    # TODO: implement
    return -1


def _run_self_checks() -> None:
    big = [1_000_000_000] * 100_000
    cases = [
        ("example 1", [4, 2, 4, 3, 4, 2], 1, 3),
        ("example 2", [1, 2, 3, 1, 2], 2, 0),
        ("example 3", [2, 1, 2, 3, 1, 2, 1], 1, 5),
        ("extra: single song", [9], 1, 0),
        ("extra: one artist repeated", [5, 5, 5, 5], 1, 3),
        ("extra: short block in the middle", [1, 2, 1, 3, 1, 2, 3, 3], 2, 2),
        ("extra: large IDs", [1_000_000_000, 7, 1_000_000_000], 1, 1),
        ("extra: 10^5 copies of one artist", big, 1, 99_999),
    ]

    for name, songs, cap, expected in cases:
        actual = min_trim_length(songs, cap)
        status = "PASS" if actual == expected else "FAIL"
        print(f"{status} {name}: expected={expected} got={actual}")


if __name__ == "__main__":
    _run_self_checks()
