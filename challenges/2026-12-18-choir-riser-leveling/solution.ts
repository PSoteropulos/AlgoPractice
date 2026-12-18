// Return, for every window of k consecutive risers, the minimum total cost to
// level all of them to one common integer height. Values stay below 2^53, so
// a plain number is exact.
function minLevelingCosts(heights: number[], k: number): number[] {
  // TODO: implement
  return [];
}

type Case = [name: string, heights: number[], k: number, expected: number[]];

const big = 1_000_000_000;
const rampHeights = Array.from({ length: 100000 }, (_, i) => i + 1);
const rampExpected: number[] = new Array(50000).fill(625025000);

const cases: Case[] = [
  ["example 1: odd window", [4, 1, 7, 3, 10], 3, [6, 6, 7]],
  ["example 2: pairs", [5, 2, 2, 8], 2, [3, 0, 6]],
  ["example 3: even window with duplicates", [6, 2, 9, 2, 5, 11], 4, [11, 10, 13]],
  ["edge: k = 1 is always free", [3, 8, 1], 1, [0, 0, 0]],
  ["edge: already level", [5, 5, 5, 5], 3, [0, 0]],
  ["edge: answer needs 64 bits", [big, 1, big, 1, big, 1, 1], 7, [2999999997]],
  ["edge: 100000 risers, k = 50001", rampHeights, 50001, rampExpected],
];

const show = (xs: number[]): string => (xs.length <= 10 ? `[${xs.join(", ")}]` : `<${xs.length} items>`);

for (const [name, heights, k, expected] of cases) {
  const actual = minLevelingCosts(heights, k);
  const ok = actual.length === expected.length && actual.every((v, i) => v === expected[i]);
  const status = ok ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${show(expected)} actual=${show(actual)}`);
}
