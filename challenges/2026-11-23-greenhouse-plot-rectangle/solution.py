from typing import List


def largest_plot_area(fertility: List[List[int]], threshold: int) -> int:
    """Return the largest area of an axis-aligned rectangle of cells, all with
    fertility >= threshold (see problem.md)."""
    # TODO: implement
    return -1


def _run_self_checks() -> None:
    full = [[10_000] * 200 for _ in range(200)]
    checker = [[(r + c) % 2 for c in range(6)] for r in range(5)]
    cases = [
        ("example 1", [[5, 3, 1, 4], [4, 6, 7, 3], [2, 5, 8, 9]], 3, 6),
        ("example 2", [[2, 7], [9, 1]], 10, 0),
        ("example 3", [[4, 4, 4, 4, 0, 4], [0, 4, 4, 4, 4, 4], [4, 4, 4, 4, 4, 0]], 4, 9),
        ("extra: single cell passes", [[7]], 7, 1),
        ("extra: single cell fails", [[6]], 7, 0),
        ("extra: threshold 0 accepts all", [[0, 0, 0], [0, 0, 0]], 0, 6),
        ("extra: checkerboard", checker, 1, 1),
        ("extra: staircase", [[1, 0, 1, 1, 1], [1, 1, 1, 1, 0], [1, 1, 1, 0, 1], [1, 1, 0, 1, 1]], 1, 6),
        ("extra: 200x200 all usable", full, 10_000, 40_000),
    ]

    for name, grid, threshold, expected in cases:
        actual = largest_plot_area(grid, threshold)
        status = "PASS" if actual == expected else "FAIL"
        print(f"{status} {name}: expected={expected} got={actual}")


if __name__ == "__main__":
    _run_self_checks()
