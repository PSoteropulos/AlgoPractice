from typing import List


def first_break(flags: str, words: List[str]) -> int:
    """Return the index where the clerk's notes first stop matching any
    one-to-one flag/word codebook, min(len) if only the lengths differ,
    or -1 if the notes are fully consistent."""
    # TODO: implement
    return 0


def _run_self_checks() -> None:
    cases = [
        ("example 1: fully consistent", "ABAC", ["sail", "port", "sail", "dock"], -1),
        ("example 2: flag reused for a new word", "ABBA", ["north", "south", "south", "west"], 3),
        ("example 3: word reused by a new flag", "ABC", ["red", "blue", "red"], 2),
        ("edge: single pair", "Z", ["zulu"], -1),
        ("edge: more words than flags", "AA", ["x", "x", "y"], 2),
        ("edge: more flags than words", "ABAB", ["a", "b", "a"], 3),
        ("edge: break wins over length mismatch", "AAB", ["x", "y"], 1),
        ("edge: two flags, one word", "AB", ["go", "go"], 1),
    ]

    for name, flags, words, expected in cases:
        actual = first_break(flags, list(words))
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
