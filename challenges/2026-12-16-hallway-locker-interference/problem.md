# Hallway Locker Interference

**Difficulty:** Medium
**Topic:** Bit Manipulation (also: Sliding Window)

## Description

A school hallway has `n` electronic lockers in a single row, numbered `0` to
`n - 1`. Locker `i` is programmed with a 30-bit access code `codes[i]`.

The lockers talk to each other over a short-range radio. Two lockers `i` and
`j` (with `i < j`) are **in range** of each other when they are at most `k`
positions apart, that is, when `j - i <= k`.

Every in-range pair produces some interference. The interference between
lockers `i` and `j` is `codes[i] XOR codes[j]`, where `XOR` is the bitwise
exclusive OR. Two lockers with the same code produce `0` interference.

Return the **total interference**: the sum of `codes[i] XOR codes[j]` over
every pair `(i, j)` with `0 <= i < j < n` and `j - i <= k`. Each unordered
pair is counted once. The total can be very large, so return it
**modulo `10^9 + 7`**.

## Examples

### Example 1

**Input:** `codes = [4, 7, 1, 4]`, `k = 2`

**Output:** `22`

**Explanation:** The pairs at most 2 positions apart are:

| Pair `(i, j)` | Codes  | XOR |
|---------------|--------|-----|
| (0, 1)        | 4, 7   | 3   |
| (0, 2)        | 4, 1   | 5   |
| (1, 2)        | 7, 1   | 6   |
| (1, 3)        | 7, 4   | 3   |
| (2, 3)        | 1, 4   | 5   |

The pair `(0, 3)` is 3 positions apart, so it is not in range.
The total is `3 + 5 + 6 + 3 + 5 = 22`.

### Example 2

**Input:** `codes = [9, 9, 9]`, `k = 2`

**Output:** `0`

**Explanation:** Every pair is in range, but all codes are equal, so every
XOR is `0`.

### Example 3

**Input:** `codes = [1, 2, 3, 4, 5]`, `k = 10`

**Output:** `42`

**Explanation:** `k` is larger than any distance in the row, so all 10 pairs
are in range. Their XORs are:

- from locker 0 (`1`): `1^2 = 3`, `1^3 = 2`, `1^4 = 5`, `1^5 = 4` (sum 14)
- from locker 1 (`2`): `2^3 = 1`, `2^4 = 6`, `2^5 = 7` (sum 14)
- from locker 2 (`3`): `3^4 = 7`, `3^5 = 6` (sum 13)
- from locker 3 (`4`): `4^5 = 1` (sum 1)

The total is `14 + 14 + 13 + 1 = 42`.

## Constraints

- `1 <= n == codes.length <= 10^5`
- `0 <= codes[i] < 2^30`
- `1 <= k <= 10^5` (`k` may be larger than `n - 1`)
- An `O(n * k)` pairwise loop is too slow for the largest inputs. Aim for
  `O(n * B)` time, where `B = 30` is the number of bits.

## Follow-up

1. The exact total (before the modulo) can exceed `2^53`, and even reach about
   `2.7 * 10^18`. Where in your solution do intermediate values get large, and
   how do you keep them safe in a language whose numbers are 64-bit floats?
2. Replace `XOR` with `AND` (or with `OR`). How does the per-bit counting
   change?
3. Instead of a fixed `k`, answer many queries `(l, r)`: the total XOR over
   all pairs inside `codes[l..r]`. Can you answer each query in `O(B)` after
   `O(n * B)` preprocessing?
