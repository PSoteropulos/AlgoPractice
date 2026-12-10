from typing import List


def count_paver_layouts(patio: List[str], max_squares: int) -> int:
    """Return the number of ways to cover every '.' cell of `patio` with
    1x2 bricks (unlimited) and 2x2 slabs (at most `max_squares`), leaving
    every '#' cell uncovered."""
    # TODO: implement
    return 0


def _run_self_checks() -> None:
    open_6x6 = ["......"] * 6

    cases = [
        ("example 1", ["...", "..."], 1, 5),
        ("example 2", ["....", "...."], 1, 10),
        ("example 3: ring around a planter", ["...", ".#.", "..."], 3, 2),
        ("extra: only planters (empty layout)", ["#"], 0, 1),
        ("extra: single open cell", ["."], 5, 0),
        ("extra: 2x4 with two slabs allowed", ["....", "...."], 2, 11),
        ("extra: planters in opposite corners", ["...#", "....", "#..."], 2, 9),
        ("extra: 6x6 bricks only", open_6x6, 0, 6728),
        ("extra: 6x6 up to 2 slabs", open_6x6, 2, 92460),
        ("extra: 6x6 up to 9 slabs", open_6x6, 9, 205879),
    ]

    for name, patio, max_squares, expected in cases:
        actual = count_paver_layouts(list(patio), max_squares)
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
