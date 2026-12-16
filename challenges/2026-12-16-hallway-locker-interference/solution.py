from typing import List

MOD = 1_000_000_007


def total_interference(codes: List[int], k: int) -> int:
    """Return the sum of codes[i] XOR codes[j] over all pairs i < j with
    j - i <= k, modulo 10^9 + 7."""
    # TODO: implement
    return 0


def _run_self_checks() -> None:
    full = (1 << 30) - 1
    alternating = [0 if i % 2 == 0 else full for i in range(100000)]
    cases = [
        ("example 1: only pairs within 2 positions", [4, 7, 1, 4], 2, 22),
        ("example 2: identical codes", [9, 9, 9], 2, 0),
        ("example 3: k larger than the row", [1, 2, 3, 4, 5], 10, 42),
        ("edge: single locker", [6], 1, 0),
        ("edge: same-parity distances cancel", [0, 8, 0, 8, 0], 3, 48),
        ("edge: 100000 alternating, neighbors only", alternating, 1, 107806566),
        ("edge: 100000 alternating, all pairs (needs modulo)", alternating, 100000, 709518234),
    ]

    for name, codes, k, expected in cases:
        actual = total_interference(codes, k)
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
