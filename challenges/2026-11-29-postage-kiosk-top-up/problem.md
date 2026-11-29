# Postage Kiosk Top-Up

**Difficulty:** Hard
**Topic:** Greedy (reach extension)

## Description

A small post office counter keeps a drawer of loose postage stamps. The drawer
holds the stamps in `stamps`, where `stamps[i]` is the face value of one
physical stamp. Values can repeat, and each physical stamp can be used **at
most once** when paying for a package.

The clerk wants to be able to pay **every** postage amount from `1` up to
`target` (inclusive) **exactly**, by sticking on some subset of the stamps in
the drawer. The stamps on one package must add up to exactly the postage, with
no overpaying.

The drawer may not be enough, so the clerk can buy extra stamps from a kiosk.
The kiosk sells the face values listed in `shop`, all different, with an
**unlimited supply** of each. Every stamp bought is added to the drawer and
counts as one purchase, whatever its value.

Return the **minimum number of stamps the clerk must buy** so that every amount
`1, 2, ..., target` can be paid exactly from the drawer. If no number of
purchases can do it, return `-1`.

Each amount is checked on its own: paying for amount `x` uses some subset of
the drawer, and paying for amount `y` may reuse the same stamps.

## Examples

**Example 1**

```
Input:  stamps = [1, 3], shop = [2, 5], target = 10
Output: 2
```
Explanation: buy one `2` and one `5`. The drawer is then `[1, 2, 3, 5]`, and
every amount from `1` to `11` can be paid, for example `4 = 1 + 3`,
`7 = 2 + 5`, `9 = 1 + 3 + 5`, `10 = 2 + 3 + 5`. One purchase is not enough: the
drawer would total at most `1 + 3 + 5 = 9`, so `10` could never be paid.

**Example 2**

```
Input:  stamps = [], shop = [1, 4], target = 20
Output: 8
```
Explanation: buy three `1`s and five `4`s. The drawer `[1, 1, 1, 4, 4, 4, 4, 4]`
totals `23`, and the three `1`s can make up any remainder below `4`, so every
amount from `1` to `23` is payable. With only seven stamps you would need at
least three `1`s before a `4` is any use (two `1`s and a `4` leave `3`
unpayable), and three `1`s plus four `4`s total only `19 < 20`.

**Example 3**

```
Input:  stamps = [2, 6], shop = [3], target = 5
Output: -1
```
Explanation: no stamp in the drawer or the kiosk has value `1`, so an amount of
`1` can never be paid.

## Constraints

- `0 <= stamps.length <= 10^5`
- `1 <= stamps[i] <= 10^9`
- `1 <= shop.length <= 10^5`
- `1 <= shop[i] <= 10^9`, and all values in `shop` are distinct
- `1 <= target <= 10^9`
- The answer, when it is not `-1`, fits in a 32-bit signed integer. Sums of
  stamp values may not, so watch for overflow.

## Follow-up

Kiosk stamps now have prices: buying one stamp of value `shop[j]` costs
`price[j]`. Can you find the minimum total cost instead of the minimum count?
Does the greedy idea still work, and if not, what breaks?
