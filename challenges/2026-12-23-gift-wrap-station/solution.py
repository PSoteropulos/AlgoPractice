from typing import List


def min_packing_time(paper: List[int], bag: List[int], switch_time: int) -> int:
    """Return the minimum total minutes to pack every gift in order,
    starting with the counter set up for paper."""
    # TODO: implement
    return 0


def _run_self_checks() -> None:
    n = 100000
    big_paper = [10000 if i % 2 == 0 else 1 for i in range(n)]
    big_bag = [1 if i % 2 == 0 else 10000 for i in range(n)]
    cases = [
        ("example 1: switch there and back", [4, 9, 8, 3], [6, 2, 3, 7], 3, 18),
        ("example 2: switching never pays off", [5, 5, 5], [3, 4, 4], 5, 15),
        ("example 3: switch pays off over time", [6, 6, 6], [4, 4, 4], 5, 17),
        ("edge: single gift, switch first", [10], [1], 6, 7),
        ("edge: free switching", [3, 8, 2, 9], [5, 1, 7, 4], 0, 10),
        ("edge: stay in bags through a slow gift", [9, 9, 3, 9, 9], [1, 1, 5, 1, 1], 4, 13),
        ("edge: 100000 gifts", big_paper, big_bag, 10000, 500050000),
    ]

    for name, paper, bag, switch_time, expected in cases:
        actual = min_packing_time(list(paper), list(bag), switch_time)
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
