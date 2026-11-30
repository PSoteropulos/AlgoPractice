from typing import List, Optional


class ListNode:
    def __init__(self, val: int = 0, next: "Optional[ListNode]" = None):
        self.val = val
        self.next = next


def build_list(values: List[int]) -> Optional[ListNode]:
    dummy = ListNode()
    cur = dummy
    for v in values:
        cur.next = ListNode(v)
        cur = cur.next
    return dummy.next


def to_list(head: Optional[ListNode], limit: int = 10**6) -> List[int]:
    result = []
    node = head
    while node is not None and len(result) < limit:
        result.append(node.val)
        node = node.next
    return result


def odometer_gap(a: Optional[ListNode], b: Optional[ListNode]) -> Optional[ListNode]:
    """Return a new digit list (most significant digit first, no leading
    zeros) holding |a - b|, where a and b are digit lists in the same format."""
    # TODO: implement
    return None


def _run_self_checks() -> None:
    cases = [
        ("example 1", [7, 2, 4, 3], [5, 6, 4], [6, 6, 7, 9]),
        ("example 2: b larger, leading zeros dropped", [9, 9, 9], [1, 0, 0, 0], [1]),
        ("example 3: equal readings", [4, 0, 2], [4, 0, 2], [0]),
        ("edge: zero minus a number", [0], [1, 2, 3], [1, 2, 3]),
        ("edge: same length, b larger, top digits cancel", [5, 3, 1, 0], [5, 3, 2, 0], [1, 0]),
        ("edge: long borrow chain", [1] + [0] * 20, [1], [9] * 20),
    ]

    for name, a_vals, b_vals, expected in cases:
        result = odometer_gap(build_list(a_vals), build_list(b_vals))
        # The limit guards against accidental cycles in the returned list.
        actual = to_list(result, limit=len(a_vals) + len(b_vals) + 2)
        status = "PASS" if actual == expected else "FAIL"
        print(f"[{status}] {name}: expected={expected} actual={actual}")


if __name__ == "__main__":
    _run_self_checks()
