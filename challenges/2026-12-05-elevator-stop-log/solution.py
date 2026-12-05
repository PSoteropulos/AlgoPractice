from typing import List


def summarize_stops(floors: List[int]) -> List[str]:
    """Split the elevator log into greedy one-floor-step segments (each with a
    fixed direction) and return their summary strings in log order."""
    # TODO: implement
    return []


def _run_self_checks() -> None:
    cases = [
        ("example 1", [3, 4, 5, 6, 9, 8, 7], ["3->6", "9->7"]),
        ("example 2: turnaround is not shared", [1, 2, 3, 2, 1, 1, 0], ["1->3", "2->1", "1->0"]),
        ("example 3: basements, repeats and jumps", [-2, -1, 5, 5, 4, 2], ["-2->-1", "5", "5->4", "2"]),
        ("edge: empty log", [], []),
        ("edge: single stop", [7], ["7"]),
        ("edge: zigzag pairs", [4, 5, 4, 5], ["4->5", "4->5"]),
        ("edge: extreme floors", [10000, -10000], ["10000", "-10000"]),
    ]

    for name, floors, expected in cases:
        actual = summarize_stops(list(floors))
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
