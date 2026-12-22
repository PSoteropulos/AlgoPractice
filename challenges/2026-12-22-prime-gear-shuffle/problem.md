# Prime Gear Shuffle

**Difficulty:** Medium
**Topic:** Math / Number Theory (prime factorization, GCD)

## Description

A clockmaker has `n` gearboxes in a row. Every gear in the workshop has a
**prime** number of teeth, and the **ratio** of a gearbox is the product of
the tooth counts of all gears inside it. An empty gearbox has ratio `1`.

You are given an array `ratios`, where `ratios[i]` is the ratio of gearbox
`i`. For example, a gearbox with ratio `12` holds exactly three gears, with
`2`, `2`, and `3` teeth.

In one **move**, you take a single gear out of one gearbox and put it into a
different gearbox. The first ratio is divided by that gear's tooth count and
the second ratio is multiplied by it. You may make any number of moves
(including zero). Gears are never added, removed, or thrown away, and a
gearbox can hold any number of gears.

The **harmony** of the workshop is the greatest common divisor (GCD) of all
`n` ratios.

Return an array `[harmony, moves]` where:

- `harmony` is the **largest** harmony you can reach, and
- `moves` is the **fewest** moves needed to reach that largest harmony.

## Examples

### Example 1

**Input:** `ratios = [4, 9, 6]`

**Output:** `[6, 2]`

**Explanation:** The gearboxes hold `{2, 2}`, `{3, 3}`, and `{2, 3}`. Move
one `2` from the first box to the second, and one `3` from the second box to
the first. The ratios become `[6, 6, 6]`, whose GCD is `6`. One move is not
enough: the first box has no `3` and the second box has no `2`.

### Example 2

**Input:** `ratios = [8, 1, 5, 2]`

**Output:** `[2, 2]`

**Explanation:** The gearboxes hold `{2, 2, 2}`, `{}`, `{5}`, and `{2}`.
Move one `2` from the first box to the second and another `2` from the first
box to the third. The ratios become `[2, 2, 10, 2]`, whose GCD is `2`. There
is only one `5`, so it cannot be shared by all four boxes.

### Example 3

**Input:** `ratios = [7, 3, 10]`

**Output:** `[1, 0]`

**Explanation:** No tooth count appears three times, so no prime can divide
all three ratios. The best harmony is `1`, which the workshop already has.

## Constraints

- `1 <= n == ratios.length <= 10^5`
- `1 <= ratios[i] <= 10^6`
- Both returned values fit in a 32-bit signed integer. A ratio in the middle
  of your shuffling may grow far larger than that, though, so be careful if
  you simulate moves.
- Testing every divisor up to `sqrt(ratios[i])` for every gearbox can take
  about `10^8` steps. Aim for something faster per gearbox.

## Follow-up

1. Suppose you may also **discard** gears for free. Does the largest harmony
   change? Does the fewest number of moves change?
2. Suppose you may make at most `m` moves. How would you find the largest
   harmony now, and why is that a much harder question?
