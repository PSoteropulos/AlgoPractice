from typing import List, Optional, Tuple


class ListNode:
    def __init__(self, val: int = 0, next: "Optional[ListNode]" = None):
        self.val = val
        self.next = next


def loop_duration(head: Optional[ListNode]) -> int:
    """Return the total length in seconds of the clips in the loop, or 0 if
    the reel has no loop."""
    # TODO: implement
    return -1


def _build(values: List[int], loop_to: int) -> List[ListNode]:
    nodes = [ListNode(v) for v in values]
    for i in range(len(nodes) - 1):
        nodes[i].next = nodes[i + 1]
    if loop_to >= 0:
        nodes[-1].next = nodes[loop_to]
    return nodes


def _is_unchanged(nodes: List[ListNode], values: List[int], loop_to: int) -> bool:
    last = len(nodes) - 1
    for i, node in enumerate(nodes):
        if i < last:
            want = nodes[i + 1]
        else:
            want = nodes[loop_to] if loop_to >= 0 else None
        if node.val != values[i] or node.next is not want:
            return False
    return True


def _run_self_checks() -> None:
    big = [10000] * 100000
    cases: List[Tuple[str, List[int], int, int]] = [
        ("example 1: opening clip is outside the loop", [5, 3, 8, 2], 1, 13),
        ("example 2: no loop", [4, 6, 1], -1, 0),
        ("example 3: equal lengths, different clips", [7, 7, 7, 7, 7], 3, 14),
        ("edge: empty reel", [], -1, 0),
        ("edge: single clip, no loop", [9], -1, 0),
        ("edge: single clip repeats itself", [9], 0, 9),
        ("edge: whole reel loops", [1, 2, 3, 4], 0, 10),
        ("edge: only the last clip repeats", [1, 2, 3, 4], 3, 4),
        ("edge: 100000 clips, all in the loop", big, 0, 1000000000),
        ("edge: 100000 clips, short loop at the end", big, 99997, 30000),
    ]

    for name, values, loop_to, expected in cases:
        nodes = _build(values, loop_to)
        actual = loop_duration(nodes[0] if nodes else None)
        unchanged = _is_unchanged(nodes, values, loop_to)
        status = "PASS" if actual == expected and unchanged else "FAIL"
        note = "" if unchanged else " (list was modified)"
        print(f"[{status}] {name}: expected={expected} actual={actual}{note}")


if __name__ == "__main__":
    _run_self_checks()
