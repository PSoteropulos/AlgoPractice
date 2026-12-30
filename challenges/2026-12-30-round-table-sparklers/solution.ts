function minSparklers(cheer: number[]): number {
  // TODO: implement
  return 0;
}

type Case = [string, number[], number];

const n = 100000;
const cases: Case[] = [
  ["example 1: wrap-around neighbor matters", [2, 4, 3, 1], 8],
  ["example 2: everyone ties", [5, 5, 5, 5], 4],
  ["example 3: ties next to climbs", [1, 3, 3, 2, 2, 4], 9],
  ["edge: smallest table", [0, 7, 7], 5],
  ["edge: climb crosses the wrap", [3, 4, 5, 1, 2], 15],
  ["edge: descent crosses the wrap", [2, 1, 5, 4, 3], 15],
  ["edge: 100000-guest climb (needs 64-bit)", Array.from({ length: n }, (_, i) => (i + 40000) % n), 5_000_050_000],
];

for (const [name, cheer, expected] of cases) {
  const actual = minSparklers([...cheer]);
  const status = actual === expected ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
