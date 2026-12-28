from typing import List


def last_call_minute(caller_of: List[int]) -> int:
    """Return the minute at which the last family learns the news."""
    # TODO: implement
    return -1


def _run_self_checks() -> None:
    n = 100000
    # 0 calls n-1, n-1 calls n-2, ..., 2 calls 1
    backward_chain = [-1] + [i + 1 for i in range(1, n - 1)] + [0]

    cases = [
        ("example 1", [-1, 0, 0, 0, 0, 1, 5], 4),
        ("example 2: callers with larger numbers", [-1, 4, 0, 2, 2, 0, 4], 5),
        ("example 3: single family", [-1], 0),
        ("edge: one family calls everyone", [-1, 0, 0, 0, 0, 0], 5),
        ("edge: the last family called has its own list", [-1, 0, 0, 0, 3, 3], 5),
        ("large: backward chain", backward_chain, 99999),
    ]

    for name, caller_of, expected in cases:
        actual = last_call_minute(list(caller_of))
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
