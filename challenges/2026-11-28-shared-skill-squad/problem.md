# Shared Skill Squad

**Difficulty:** Medium
**Topic:** Bit Manipulation (greedy bit-by-bit)

## Description

A robotics league keeps a roster of `n` robots. Each robot `i` has a
**skill mask** `skills[i]`, a non-negative integer where bit `b` is set if the
robot has certified skill `b`.

For a tournament you must send a **squad of exactly `k` different robots**
(chosen by index, so two robots with equal masks are still different robots).
A skill counts for the squad only if **every** robot in the squad has it, so
the squad's **shared mask** is the bitwise AND of the skill masks of its `k`
robots.

Skill `b` is worth `2^b` points. That makes a squad's score equal to its shared
mask read as an integer.

Given `skills` and `k`, return the **largest shared mask** that any squad of
exactly `k` robots can have.

## Examples

**Example 1**

```
Input:  skills = [12, 13, 7, 15, 4], k = 2
Output: 13
```
Explanation: in binary the masks are `1100`, `1101`, `0111`, `1111` and `0100`.
The squad of robots 1 and 3 has shared mask `1101 & 1111 = 1101 = 13`.
No other pair does better. For example, `12 & 15 = 12`, `7 & 15 = 7` and
`12 & 13 = 12`.

**Example 2**

```
Input:  skills = [6, 5, 3, 7], k = 3
Output: 4
```
Explanation: the masks are `110`, `101`, `011` and `111`. The four possible
squads of three give:
- `{6, 5, 7}`: `110 & 101 & 111 = 100 = 4`
- `{6, 3, 7}`: `010 = 2`
- `{5, 3, 7}`: `001 = 1`
- `{6, 5, 3}`: `000 = 0`

The best is `4`.

**Example 3**

```
Input:  skills = [8, 7, 7, 1], k = 2
Output: 7
```
Explanation: robot 0 is the only one with the high skill `8` (`1000`), so any
squad containing it has shared mask `8 & x = 0` for every other `x` here. The
two robots with mask `7` (`0111`) are different robots, and together they keep
all three of their skills: `7 & 7 = 7`.

## Constraints

- `1 <= k <= n == skills.length <= 10^5`
- `0 <= skills[i] <= 10^9`

## Follow-up

Return the number of different squads (sets of `k` indices) that achieve the
largest shared mask, modulo `10^9 + 7`. Can you get it with almost no extra
work beyond your answer to the main problem?
