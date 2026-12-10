function countPaverLayouts(patio: string[], maxSquares: number): number {
  // TODO: implement
  return 0;
}

type Case = [string, string[], number, number];

const open6x6: string[] = Array.from({ length: 6 }, () => "......");

const cases: Case[] = [
  ["example 1", ["...", "..."], 1, 5],
  ["example 2", ["....", "...."], 1, 10],
  ["example 3: ring around a planter", ["...", ".#.", "..."], 3, 2],
  ["extra: only planters (empty layout)", ["#"], 0, 1],
  ["extra: single open cell", ["."], 5, 0],
  ["extra: 2x4 with two slabs allowed", ["....", "...."], 2, 11],
  ["extra: planters in opposite corners", ["...#", "....", "#..."], 2, 9],
  ["extra: 6x6 bricks only", open6x6, 0, 6728],
  ["extra: 6x6 up to 2 slabs", open6x6, 2, 92460],
  ["extra: 6x6 up to 9 slabs", open6x6, 9, 205879],
];

for (const [name, patio, maxSquares, expected] of cases) {
  const actual = countPaverLayouts([...patio], maxSquares);
  const status = actual === expected ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
