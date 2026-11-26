from typing import List


def best_hike(parent: List[int], values: List[int]) -> int:
    """Return the maximum score of a downhill hike using at most one free pass."""
    # TODO: implement
    return -1


if __name__ == "__main__":
    big_n = 100000
    chain_parent = [-1] + list(range(big_n - 1))
    chain_values = [1] * big_n
    chain_values[50000] = -10000
    tests = [
        ("example 1", [-1, 0, 0, 1, 1, 2, 5], [3, -2, 4, -10, 5, -6, 8], 15),
        ("example 2", [-1, 0, 1], [-5, -1, -7], 0),
        ("example 3", [-1, 2, 3, 4, 0], [6, 9, -5, 4, -5], 14),
        ("extra: single positive", [-1], [7], 7),
        ("extra: single negative", [-1], [-3], 0),
        ("extra: skip the bad summit", [-1, 0, 1, 1, 3], [-100, 4, 9, -7, 10], 14),
        ("extra: long chain", chain_parent, chain_values, 99999),
    ]
    for name, parent, values, expected in tests:
        got = best_hike(parent, values)
        print(f"{'PASS' if got == expected else 'FAIL'} {name}: expected={expected} got={got}")
