from typing import List


def max_min_light(light: List[int], w: int, k: int) -> int:
    """Return the largest possible minimum light level across all trays after
    mounting at most k strips, each covering exactly w consecutive trays."""
    # TODO: implement
    return -1


def _run_self_checks() -> None:
    big_n = 99999
    uniform = [10**9] * big_n
    mixed = [(i * 7919) % 1000003 for i in range(100000)]

    cases = [
        ("example 1: two separate dim trays", [2, 1, 4, 1, 3], 2, 4, 3),
        ("example 2: strips cannot hang off the end", [5, 5, 0], 2, 4, 4),
        ("example 3: one strip covers the whole bench", [3, 3, 3, 3], 4, 2, 5),
        ("edge: no strips at all", [7, 1, 9], 2, 0, 1),
        ("edge: single tray, huge k", [0], 1, 10**9, 10**9),
        ("edge: w = 1, level the row", [1, 2, 3], 1, 3, 3),
        ("edge: 99999 bright trays, w = 3 (answer > 2^31)", uniform, 3, 10**9, 1000030000),
        ("edge: 100000 mixed trays, w = 500", mixed, 500, 10**9, 5042973),
    ]

    for name, light, w, k, expected in cases:
        actual = max_min_light(list(light), w, k)
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
