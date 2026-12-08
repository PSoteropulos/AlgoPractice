function minWalkDistance(positions: number[], types: number[], need: number[]): number {
  // TODO: implement
  return 0;
}

type Case = [string, number[], number[], number[], number];

const N = 100000;
const evenlySpaced: number[] = Array.from({ length: N }, (_, i) => i * 10);
const alternatingKinds: number[] = Array.from({ length: N }, (_, i) => i % 2);
const wideSpaced: number[] = Array.from({ length: N }, (_, i) => i * 10000);
const cyclingKinds: number[] = Array.from({ length: N }, (_, i) => i % 3);

const cases: Case[] = [
  ["example 1", [1, 3, 4, 8, 10, 11], [0, 1, 0, 2, 1, 2], [1, 1, 1], 5],
  ["example 2: duplicate positions, counts of 2", [0, 2, 2, 5, 6, 9, 12], [1, 0, 1, 1, 0, 0, 1], [2, 2], 4],
  ["example 3: not enough kind-1 stalls", [5, 7, 9], [0, 0, 1], [1, 2], -1],
  ["extra: empty shopping list", [3, 8], [0, 1], [0, 0], 0],
  ["extra: everything at one mile marker", [4, 4, 4], [2, 0, 1], [1, 1, 1], 0],
  ["extra: kind with need 0 is ignored", [0, 10, 20, 21], [2, 0, 1, 0], [1, 1, 0], 1],
  ["extra: 100000 stalls, need every stall", evenlySpaced, alternatingKinds, [N / 2, N / 2], 999990],
  ["extra: 100000 stalls, three kinds cycling", wideSpaced, cyclingKinds, [1, 1, 1], 20000],
];

for (const [name, positions, types, need, expected] of cases) {
  const actual = minWalkDistance([...positions], [...types], [...need]);
  const status = actual === expected ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
