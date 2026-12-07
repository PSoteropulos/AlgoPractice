function minLightingCost(n: number, lights: number[][]): number {
  // TODO: implement
  return 0;
}

type Case = [string, number, number[][], number];

const BIG = 100000;
const singlesPlusWide: number[][] = Array.from({ length: BIG }, (_, i) => [i, i, 1]);
singlesPlusWide.push([0, BIG - 1, 1e9]);
const priceySingles: number[][] = Array.from({ length: BIG }, (_, i) => [i, i, 1e9]);
const pairsPlusWide: number[][] = Array.from({ length: BIG }, (_, i) => [i, Math.min(i + 1, BIG - 1), 1]);
pairsPlusWide.push([0, BIG - 1, 60000]);

const cases: Case[] = [
  ["example 1", 7, [[0, 3, 5], [4, 6, 5], [0, 1, 2], [2, 5, 4], [6, 6, 1], [1, 4, 3]], 7],
  ["example 2: stall 2 never lit", 5, [[0, 1, 3], [3, 4, 2], [1, 1, 1]], -1],
  ["example 3: overlap is cheapest", 4, [[0, 2, 3], [1, 3, 3], [0, 1, 4], [2, 3, 4], [3, 3, 5]], 6],
  ["extra: single stall, pick cheaper duplicate", 1, [[0, 0, 7], [0, 0, 3]], 3],
  ["extra: stall 0 never lit", 3, [[1, 2, 1]], -1],
  ["extra: 100000 cheap singles beat one wide light", BIG, singlesPlusWide, 100000],
  ["extra: 100000 singles at 10^9 each (64-bit total)", BIG, priceySingles, 1e14],
  ["extra: 100000 overlapping pairs vs one wide light", BIG, pairsPlusWide, 50000],
];

for (const [name, n, lights, expected] of cases) {
  const actual = minLightingCost(n, lights.map((l) => [...l]));
  const status = actual === expected ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
