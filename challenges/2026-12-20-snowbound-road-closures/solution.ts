// Return answer where answer[k] is the size of the largest cluster of towns
// right after the first k + 1 road closures.
function largestClusterAfterClosures(n: number, roads: number[][], closures: number[]): number[] {
  // TODO: implement
  return [];
}

type Case = [string, number, number[][], number[], number[]];

const bigN = 100000;
const pathRoads: number[][] = Array.from({ length: bigN - 1 }, (_, i) => [i, i + 1]);
const pathClosures: number[] = Array.from({ length: bigN - 1 }, (_, i) => i);
const pathExpected: number[] = Array.from({ length: bigN - 1 }, (_, k) => bigN - 1 - k);

const cases: Case[] = [
  ["example 1: closing a cycle road splits nothing",
    5, [[0, 1], [1, 2], [2, 3], [3, 4], [1, 3]], [2, 0, 3], [5, 4, 3]],
  ["example 2: duplicate roads",
    6, [[0, 1], [2, 3], [3, 4], [1, 2], [0, 1], [4, 5]], [3, 0, 4, 2], [4, 4, 4, 2]],
  ["example 3: everything closes", 4, [[0, 1], [2, 3]], [1, 0], [2, 1]],
  ["edge: single town, no roads", 1, [], [], []],
  ["edge: no closures", 3, [[0, 1], [1, 2]], [], []],
  ["edge: 100000-town chain closed west to east", bigN, pathRoads, pathClosures, pathExpected],
];

for (const [name, n, roads, closures, expected] of cases) {
  const actual = largestClusterAfterClosures(n, roads.map((r) => [...r]), [...closures]);
  const ok = Array.isArray(actual) && actual.length === expected.length && actual.every((v, i) => v === expected[i]);
  const status = ok ? "PASS" : "FAIL";
  if (expected.length > 20) {
    console.log(`[${status}] ${name}: expected length=${expected.length} actual length=${actual.length}`);
  } else {
    console.log(`[${status}] ${name}: expected=[${expected.join(", ")}] actual=[${actual.join(", ")}]`);
  }
}
