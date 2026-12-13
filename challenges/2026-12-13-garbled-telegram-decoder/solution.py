from typing import List


def min_corrections(s: str, words: List[str]) -> int:
    """Return the minimum total corrections needed to cut s into pieces that
    each match a codebook word with at most one differing letter, or -1 if
    no valid cut exists."""
    # TODO: implement
    return 0


def _run_self_checks() -> None:
    cases = [
        ("example 1: two damaged words", "cqtdig", ["cat", "dog"], 2),
        ("example 2: exact split beats longest match", "abzde", ["abc", "de", "ab", "zde"], 0),
        ("example 3: no valid cut", "hello", ["help", "lo"], -1),
        ("edge: single damaged letter", "a", ["b"], 1),
        ("edge: two damaged letters in one word", "xxt", ["cat"], -1),
        ("edge: reuse short words", "aaaa", ["a", "aa"], 0),
        ("edge: mix of exact and damaged", "meetatdawm", ["meet", "at", "dawn", "dusk"], 1),
    ]

    for name, s, words, expected in cases:
        actual = min_corrections(s, list(words))
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
