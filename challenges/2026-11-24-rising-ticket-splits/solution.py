from typing import List


def rising_splits(s: str) -> List[List[str]]:
    """Return every way to cut s into 2+ strictly increasing pieces (no
    leading zeros), ordered by piece lengths left to right (see problem.md)."""
    # TODO: implement
    return [["?"]]


def _run_self_checks() -> None:
    cases = [
        ("example 1", "1234", [["1", "2", "3", "4"], ["1", "2", "34"], ["1", "234"], ["12", "34"]]),
        ("example 2", "10203", [["10", "203"]]),
        ("example 3", "11111", [["1", "1111"], ["11", "111"]]),
        ("extra: single digit cannot be split", "9", []),
        ("extra: lone zero is a valid first piece", "01", [["0", "1"]]),
        ("extra: leading zeros block every split", "0012", []),
        ("extra: repeated block", "100100100", [["100", "100100"]]),
    ]

    for name, s, expected in cases:
        actual = rising_splits(s)
        status = "PASS" if actual == expected else "FAIL"
        print(f"{status} {name}: expected={expected} got={actual}")


if __name__ == "__main__":
    _run_self_checks()
