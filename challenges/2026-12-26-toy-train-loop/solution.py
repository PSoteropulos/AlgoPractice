def count_train_loops(straight: int, left: int, right: int) -> int:
    """Return how many different strings of all the pieces form a valid loop."""
    # TODO: implement
    return -1


def _run_self_checks() -> None:
    cases = [
        ("example 1: ring with repeated strings", 2, 4, 0, 3),
        ("example 2: one inward corner", 2, 5, 1, 8),
        ("example 3: closes only by reusing a cell", 0, 4, 4, 0),
        ("edge: single straight piece", 1, 0, 0, 0),
        ("edge: smallest loop, clockwise", 0, 0, 4, 1),
        ("edge: odd number of pieces", 3, 4, 0, 0),
        ("edge: curves only", 0, 8, 4, 3),
        ("edge: 18 pieces", 6, 8, 4, 25506),
    ]

    for name, straight, left, right, expected in cases:
        actual = count_train_loops(straight, left, right)
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
