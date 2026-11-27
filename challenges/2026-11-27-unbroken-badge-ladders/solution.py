from typing import List


def count_unbroken_codes(codes: List[str]) -> int:
    """Return the number of distinct codes whose every non-empty prefix is in the log."""
    # TODO: implement
    return -1


if __name__ == "__main__":
    tall_ladder = ["a" * k for k in range(1, 31)] + ["b" * k for k in range(2, 31)]
    tests = [
        ("example 1", ["a", "ab", "abc", "bcd", "abd", "bc", "x", "xyz"], 5),
        ("example 2", ["go", "g", "go", "gone", "gon", "g"], 4),
        ("example 3", ["abc", "bcd"], 0),
        ("extra: single letter", ["z"], 1),
        ("extra: gap in the middle", ["m", "mo", "moon", "moonlit", "mood"], 2),
        ("extra: tall ladder plus orphan branch", tall_ladder, 30),
    ]
    for name, codes, expected in tests:
        got = count_unbroken_codes(list(codes))
        print(f"{'PASS' if got == expected else 'FAIL'} {name}: expected={expected} got={got}")
