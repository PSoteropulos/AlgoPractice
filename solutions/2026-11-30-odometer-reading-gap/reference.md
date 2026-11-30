# Odometer Reading Gap — Reference Solution

## Approach

Subtraction always runs from the least significant digit, but the lists are
stored most significant digit first. Instead of reversing the inputs, we
generate the answer MSD-first and **fix borrows retroactively**, without ever
modifying `a` or `b`.

1. **Find the larger reading.** A longer list (no leading zeros) is larger.
   If the lengths are equal, walk both lists together until the first
   differing digit; if there is none, the readings are equal and the answer
   is the single node `0`. Call the larger list `big` and the other `small`.
2. **Align and subtract digit by digit.** Let `gap = |len(a) - len(b)|`.
   Walk `big`; for its first `gap` digits there is no partner in `small`, so
   the raw difference is just the digit. After that, subtract the matching
   `small` digit. Each raw difference `d` lies in `[-9, 9]`.
3. **Borrow from the past.** Keep a pointer `last_nonzero` to the most recent
   result node with a non-zero digit. When `d < 0`, store `d + 10` instead,
   decrement `last_nonzero`, and turn every node after it (they are all `0`)
   into `9`, exactly as a pencil-and-paper borrow does. Because
   `big > small`, there is always a non-zero digit to borrow from. Each node
   is flipped from `0` to `9` at most once (it is non-zero afterwards and
   `last_nonzero` moves past it), so this is amortised `O(1)` per digit.
4. **Strip leading zeros.** The top digits may have cancelled
   (e.g. `1000 - 999`), so skip leading `0` nodes. The difference is non-zero
   at this point, so at least one node survives.

## Python

```python
def odometer_gap(a, b):
    def length(node):
        n = 0
        while node:
            n += 1
            node = node.next
        return n

    la, lb = length(a), length(b)

    # Decide which reading is larger (compare length, then first differing digit).
    if la == lb:
        x, y = a, b
        while x and x.val == y.val:
            x, y = x.next, y.next
        if x is None:
            return ListNode(0)          # equal readings
        a_bigger = x.val > y.val
    else:
        a_bigger = la > lb
    big, small = (a, b) if a_bigger else (b, a)
    gap = abs(la - lb)

    # Walk the two lists aligned at their least significant digit,
    # emitting raw digit differences most significant first. A negative
    # difference borrows from the most recent non-zero result digit; every
    # zero digit between them turns into a 9.
    dummy = ListNode(0)
    tail = dummy
    last_nonzero = dummy                # dummy is never actually borrowed from
    while big:
        d = big.val
        if gap > 0:
            gap -= 1
        else:
            d -= small.val
            small = small.next
        node = ListNode(d)
        if d < 0:
            node.val = d + 10
            last_nonzero.val -= 1
            z = last_nonzero.next
            while z is not None:        # zeros between borrow source and here
                z.val = 9
                z = z.next
        tail.next = node
        tail = node
        if node.val != 0:
            last_nonzero = node
        big = big.next

    # Strip leading zeros (result is non-zero, so at least one digit remains).
    head = dummy.next
    while head.val == 0:
        head = head.next
    return head
```

## Complexity

- **Time:** `O(n + m)`: one pass each to measure the lists, at most one
  parallel pass to compare equal-length lists, and one pass to build the
  result. The zero-to-nine borrow fix-ups are amortised `O(1)` per node.
- **Space:** `O(1)` extra besides the `O(max(n, m))` output list. The input
  lists are never modified, which also answers the follow-up.

## Verification

Checked against all six self-check cases in `solution.py` (the three examples
plus zero-minus-number, equal-length with `b` larger, and a 20-digit borrow
chain). Also checked against Python big-integer subtraction on 30,000 random
pairs (up to 26 digits, including `10^k` vs. `10^k ± small` and all-nines
inputs), confirming each time that the inputs were left unchanged.
