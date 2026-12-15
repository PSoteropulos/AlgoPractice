from typing import List, Optional


class ListNode:
    def __init__(self, val: int = 0, next: "Optional[ListNode]" = None):
        self.val = val
        self.next = next


def ascending_lineup(head: Optional[ListNode]) -> Optional[ListNode]:
    """Remove every person shorter than the most recent person who stayed,
    and return the head of the resulting non-decreasing line."""
    # TODO: implement
    return head


def _build(values: List[int]) -> "tuple[Optional[ListNode], List[ListNode]]":
    nodes = [ListNode(v) for v in values]
    for a, b in zip(nodes, nodes[1:]):
        a.next = b
    return (nodes[0] if nodes else None), nodes


def _collect(head: Optional[ListNode], limit: int) -> List[ListNode]:
    out = []
    while head is not None and len(out) <= limit:
        out.append(head)
        head = head.next
    return out


def _run_self_checks() -> None:
    long_rising = list(range(1, 100001))
    cases = [
        ("example 1: dips are removed, ties stay", [150, 160, 155, 170, 165, 170], [150, 160, 170, 170]),
        ("example 2: strictly decreasing line", [180, 170, 160], [180]),
        ("example 3: compare with last who stayed", [5, 1, 2, 3, 4, 6], [5, 6]),
        ("edge: empty line", [], []),
        ("edge: single person", [7], [7]),
        ("edge: all equal heights", [4, 4, 4, 4], [4, 4, 4, 4]),
        ("edge: tall last person after many dips", [9, 3, 8, 2, 7, 1, 9, 10, 9], [9, 9, 10]),
        ("edge: 100000 already rising", long_rising, long_rising),
    ]

    for name, values, expected in cases:
        head, originals = _build(values)
        original_ids = {id(n) for n in originals}
        result_nodes = _collect(ascending_lineup(head), len(values))
        actual = [n.val for n in result_nodes]
        reused = all(id(n) in original_ids for n in result_nodes)
        ok = actual == expected and reused
        status = "PASS" if ok else "FAIL"
        shown = actual if len(actual) <= 12 else f"<{len(actual)} values>"
        want = expected if len(expected) <= 12 else f"<{len(expected)} values>"
        note = "" if reused else " (new nodes created)"
        print(f"[{status}] {name}: expected={want} actual={shown}{note}")


if __name__ == "__main__":
    _run_self_checks()
