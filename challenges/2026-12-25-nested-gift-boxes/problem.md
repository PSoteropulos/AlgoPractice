# Nested Gift Boxes

**Difficulty:** Easy
**Topic:** Stacks / Queues (nesting with a stack)

## Description

A prankster packs gifts inside boxes inside bigger boxes. Every step is
recorded in an integer array `log`, in the order it happened. Each entry `e`
is one of:

- `e > 0`: a new empty box is opened. The box itself weighs `e` grams. It is
  placed inside the innermost box that is currently open, or on the table if
  no box is open.
- `e < 0`: a gift weighing `-e` grams is placed directly inside the innermost
  open box.
- `e == 0`: the innermost open box is sealed. Nothing more can be put in it.

The **contents** of a box are everything inside it at any depth: all the
gifts, plus all the inner boxes themselves. A box is **overstuffed** if its
contents weigh **strictly more** than the box itself.

Return the **number of overstuffed boxes**.

The log is always valid: gifts are only placed while a box is open, `0` only
appears while a box is open, and every box is sealed by the end. Several
separate boxes may be packed on the table, one after another.

## Examples

### Example 1

**Input:** `log = [10, -3, 4, -6, 0, 0]`

**Output:** `2`

**Explanation:** The boxes, in the order they are sealed:

| Box weight | Contents | Overstuffed? |
|------------|----------|--------------|
| 4 | gift 6 = 6 | yes, 6 > 4 |
| 10 | gift 3 + inner box 4 + its gift 6 = 13 | yes, 13 > 10 |

The inner box's own weight matters: the two gifts alone weigh only 9.

### Example 2

**Input:** `log = [5, -5, 0, 9, 3, 0, 2, -4, 0, 0]`

**Output:** `1`

**Explanation:** Two separate boxes are packed on the table.

| Box weight | Contents | Overstuffed? |
|------------|----------|--------------|
| 5 | gift 5 = 5 | no, 5 is not more than 5 |
| 3 | empty = 0 | no |
| 2 | gift 4 = 4 | yes, 4 > 2 |
| 9 | box 3 + box 2 + gift 4 = 9 | no, 9 is not more than 9 |

### Example 3

**Input:** `log = [7, 1, 1, 1, 0, 0, 0, -5, 0]`

**Output:** `2`

**Explanation:** Three 1-gram boxes are nested inside each other, and a gift
is added to the outer box after they are sealed.

| Box weight | Contents | Overstuffed? |
|------------|----------|--------------|
| 1 (innermost) | empty = 0 | no |
| 1 (middle) | box 1 = 1 | no |
| 1 (outer of the three) | box 1 + box 1 = 2 | yes, 2 > 1 |
| 7 | boxes 1 + 1 + 1 + gift 5 = 8 | yes, 8 > 7 |

## Constraints

- `2 <= log.length <= 10^5`
- `-10^4 <= log[i] <= 10^4`
- `log` is a valid packing log, as described above.
- Boxes may be nested up to `5 * 10^4` deep.
- Aim for `O(n)` time.

## Follow-up

1. Your solution probably uses `O(depth)` extra space for two numbers per
   open box. Can you manage with just **one** number per open box, plus a
   constant number of variables?
2. Suppose the prankster may leave some boxes open at the end of the log.
   Count the overstuffed boxes among **all** boxes, treating each open box as
   if it were sealed with its current contents. What has to change?
