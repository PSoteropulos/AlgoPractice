from typing import List


def critical_tasks(durations: List[int], deps: List[List[int]]) -> List[int]:
    """Return the indices of all critical tasks in increasing order, or an
    empty list if the dependencies contain a cycle."""
    # TODO: implement
    return []


def _run_self_checks() -> None:
    chain_n = 100000
    chain_durations = [1] * chain_n
    chain_deps = [[i, i + 1] for i in range(chain_n - 2)]  # task 99999 stands alone
    cases = [
        ("example 1: one task has slack", [3, 2, 4, 1, 2],
         [[0, 1], [0, 2], [1, 3], [2, 3], [3, 4]], [0, 2, 3, 4]),
        ("example 2: cycle means no build", [1, 1, 1], [[0, 1], [1, 2], [2, 0]], []),
        ("example 3: two separate critical tasks", [5, 2, 5, 1], [[1, 3]], [0, 2]),
        ("edge: single task", [7], [], [0]),
        ("edge: tied paths are both critical", [1, 2, 2, 1],
         [[0, 1], [0, 2], [1, 3], [2, 3]], [0, 1, 2, 3]),
        ("edge: duplicate dependency", [2, 3], [[0, 1], [0, 1]], [0, 1]),
        ("edge: cycle in one part only", [1, 1, 1, 1], [[0, 1], [2, 3], [3, 2]], []),
        ("edge: 99999-task chain plus a loner", chain_durations, chain_deps,
         list(range(chain_n - 1))),
    ]

    for name, durations, deps, expected in cases:
        actual = critical_tasks(durations, deps)
        status = "PASS" if actual == expected else "FAIL"
        shown_e = expected if len(expected) <= 10 else f"<{len(expected)} items>"
        shown_a = actual if len(actual) <= 10 else f"<{len(actual)} items>"
        print(f"[{status}] {name}: expected={shown_e} actual={shown_a}")


if __name__ == "__main__":
    _run_self_checks()
