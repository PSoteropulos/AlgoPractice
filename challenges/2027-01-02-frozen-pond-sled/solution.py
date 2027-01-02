from typing import List


def fewest_pushes(pond: List[str]) -> int:
    """Return the fewest pushes after which the sled stops on C, or -1 if it
    can never stop there."""
    # TODO: implement
    return 0


def _run_self_checks() -> None:
    # Every push moves one square, so the sled has to cross the grid step by step.
    drifts = ["S" + "*" * 199] + ["*" * 200] * 198 + ["*" * 199 + "C"]

    # One long winding corridor: even rows are open, odd rows have a single gap.
    corridor = []
    for r in range(199):
        if r % 2 == 0:
            corridor.append("." * 200)
        elif r % 4 == 1:
            corridor.append("#" * 199 + ".")
        else:
            corridor.append("." + "#" * 199)
    corridor[0] = "S" + "." * 199
    corridor[198] = "C" + "." * 199

    cases = [
        ("example 1", ["S..OC", "..*..", "#...."], 4),
        ("example 2: sliding across C does not count", ["S.C..", ".....", "..*.."], 3),
        ("example 3: only corners are reachable", ["S...", "..C.", "...."], -1),
        ("edge: C is adjacent but water lies beyond", ["SCO"], -1),
        ("edge: single column", ["S", "*", ".", "C"], 2),
        ("large: 200 x 200 snowdrifts", drifts, 398),
        ("large: 199 x 200 winding corridor", corridor, 199),
    ]

    for name, pond, expected in cases:
        actual = fewest_pushes(list(pond))
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
