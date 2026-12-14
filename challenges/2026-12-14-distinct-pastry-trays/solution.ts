function minPastriesRemoved(counts: number[]): number {
  // TODO: implement
  return 0;
}

type Case = [string, number[], number];

const cases: Case[] = [
  ["example 1: three equal trays", [3, 3, 3], 3],
  ["example 2: two pairs of duplicates", [5, 2, 5, 7, 2], 2],
  ["example 3: one tray must be emptied", [4, 4, 1, 1], 2],
  ["edge: single tray", [1], 0],
  ["edge: all ones collapse to one tray", [1, 1, 1, 1, 1], 4],
  ["edge: already distinct", [9, 1, 4, 7], 0],
  ["edge: long cascade", [6, 5, 5, 5, 5, 5, 5], 15],
  ["edge: 100000 trays of 10^9 (needs 64-bit)", new Array(100000).fill(1_000_000_000), 4_999_950_000],
];

for (const [name, counts, expected] of cases) {
  const actual = minPastriesRemoved([...counts]);
  const status = actual === expected ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
