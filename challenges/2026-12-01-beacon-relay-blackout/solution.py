from typing import List


def beacon_blackout(n: int, edges: List[List[int]], sparks: List[int], damp: List[int]) -> List[int]:
    """Return [lastMinute, darkCount] after the signal finishes spreading."""
    # TODO: implement
    return [0, 0]


if __name__ == "__main__":
    tests = [
        ("example 1", 6, [[0, 1], [1, 2], [2, 3], [3, 4], [1, 5]], [0], [], [4, 0]),
        ("example 2", 7, [[0, 1], [1, 2], [2, 3], [3, 4], [4, 5], [5, 6]], [0, 6], [3], [2, 1]),
        ("example 3", 5, [[0, 1], [2, 3]], [4], [1], [0, 4]),
        ("extra: single beacon", 1, [], [0], [], [0, 0]),
        ("extra: damp beacon forces the long way round", 6,
         [[0, 1], [1, 2], [0, 3], [3, 4], [4, 5], [5, 2]], [0], [1], [4, 1]),
    ]
    for name, n, edges, sparks, damp, expected in tests:
        got = beacon_blackout(n, [list(e) for e in edges], list(sparks), list(damp))
        print(f"{'PASS' if got == expected else 'FAIL'} {name}: expected={expected} got={got}")
