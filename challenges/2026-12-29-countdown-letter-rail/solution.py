from typing import List


def fewest_moves(start: str, messages: List[str]) -> int:
    """Return the minimum number of moves needed to show every message."""
    # TODO: implement
    return -1


def _run_self_checks() -> None:
    long_run = "a" * 99999

    cases = [
        ("example 1", "", ["snow", "snack", "sale"], 15),
        ("example 2: shared tiles stay on the rail", "party", ["parade", "part", "park"], 7),
        ("example 3: already shown", "cheers", ["cheers"], 0),
        ("edge: messages passed on the way down", "abcd", ["a", "abc", "ab"], 3),
        ("edge: longest message is not the best finish", "winter", ["winters", "ball"], 12),
        ("large: long strings that differ in the last tile", long_run + "a", [long_run + "b"], 2),
    ]

    for name, start, messages, expected in cases:
        actual = fewest_moves(start, list(messages))
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
