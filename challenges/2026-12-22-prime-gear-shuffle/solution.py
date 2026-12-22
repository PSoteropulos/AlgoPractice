from typing import List


def prime_gear_shuffle(ratios: List[int]) -> List[int]:
    """Return [harmony, moves]: the largest reachable GCD of all ratios, and
    the fewest single-gear moves needed to reach it."""
    # TODO: implement
    return []


def _run_self_checks() -> None:
    alternating = [1 if i % 2 == 0 else 720720 for i in range(100000)]
    big_primes = [999983] * 100000

    cases = [
        ("example 1: swap a 2 and a 3", [4, 9, 6], [6, 2]),
        ("example 2: one box supplies two others", [8, 1, 5, 2], [2, 2]),
        ("example 3: nothing can be shared", [7, 3, 10], [1, 0]),
        ("edge: single gearbox", [360], [360, 0]),
        ("edge: all gearboxes empty", [1, 1], [1, 0]),
        ("edge: leftover gears, repeated prime", [1024, 1, 1], [8, 6]),
        ("edge: 100000 boxes, half of them empty", alternating, [12, 150000]),
        ("edge: 100000 boxes, one large prime each", big_primes, [999983, 0]),
    ]

    for name, ratios, expected in cases:
        actual = prime_gear_shuffle(list(ratios))
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
