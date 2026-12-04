from typing import List


def rejected_clues(n: int, clues: List[List[int]]) -> List[int]:
    """Process the clues in order and return, in increasing order, the indices
    of the clues that contradict the clues accepted before them."""
    # TODO: implement
    return []


def _run_self_checks() -> None:
    cases = [
        ("example 1", 4, [[0, 1, 1], [1, 2, 1], [0, 2, 0], [2, 3, 1], [0, 3, 0]], [4]),
        ("example 2: rejected clue is forgotten", 3, [[0, 1, 1], [1, 2, 1], [2, 0, 1], [0, 2, 0]], [2]),
        ("example 3: self-referencing and repeated clues", 5,
         [[3, 3, 1], [0, 4, 0], [4, 0, 1], [1, 2, 1], [2, 1, 1], [3, 3, 0]], [0, 2]),
        ("edge: no clues at all", 3, [], []),
        ("edge: contradiction right after a same-team clue", 3, [[0, 1, 0], [0, 1, 1], [1, 2, 1], [0, 2, 1]], [1]),
        ("edge: parity carried across merged groups", 6,
         [[0, 1, 1], [2, 3, 1], [4, 5, 0], [1, 3, 0], [0, 2, 0], [5, 0, 1], [4, 1, 1], [2, 5, 0]], [6, 7]),
    ]

    for name, n, clues, expected in cases:
        actual = rejected_clues(n, [list(c) for c in clues])
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
