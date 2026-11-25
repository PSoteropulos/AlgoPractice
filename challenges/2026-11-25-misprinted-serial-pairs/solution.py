from typing import List


def count_one_off_pairs(codes: List[str]) -> int:
    """Return the number of index pairs (i, j), i < j, whose codes differ in
    exactly one position (see problem.md)."""
    # TODO: implement
    return -1


def _run_self_checks() -> None:
    cases = [
        ("example 1", ["abc", "abd", "xbc", "abc"], 4),
        ("example 2", ["k9", "k9", "k9"], 0),
        ("example 3", ["aaaa", "aaab", "aaba", "abaa", "baaa", "bbbb"], 4),
        ("extra: single code has no pairs", ["z7q"], 0),
        ("extra: length-1 codes (every distinct pair is one-off)", ["a", "b", "a", "c"], 5),
        ("extra: duplicate copies each pair separately", ["ab", "ac", "ab", "ac", "bc"], 6),
    ]

    for name, codes, expected in cases:
        actual = count_one_off_pairs(codes)
        status = "PASS" if actual == expected else "FAIL"
        print(f"{status} {name}: expected={expected} got={actual}")


if __name__ == "__main__":
    _run_self_checks()
