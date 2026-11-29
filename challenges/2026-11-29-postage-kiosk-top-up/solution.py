from typing import List


def min_stamp_purchases(stamps: List[int], shop: List[int], target: int) -> int:
    """Return the fewest kiosk stamps to buy so every amount 1..target is payable, or -1."""
    # TODO: implement
    return -1


if __name__ == "__main__":
    tests = [
        ("example 1", [1, 3], [2, 5], 10, 2),
        ("example 2", [], [1, 4], 20, 8),
        ("example 3", [2, 6], [3], 5, -1),
        ("extra: drawer already enough", [1, 2, 4], [7], 7, 0),
        ("extra: drawer stamp too big", [5], [1], 1, 1),
        ("extra: large target", [], [1, 3], 1000000000, 333333335),
    ]
    for name, stamps, shop, target, expected in tests:
        got = min_stamp_purchases(list(stamps), list(shop), target)
        print(f"{'PASS' if got == expected else 'FAIL'} {name}: expected={expected} got={got}")
