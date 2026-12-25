// Return how many boxes have contents weighing strictly more than the box
// itself.
function countOverstuffed(log: number[]): number {
  // TODO: implement
  return -1;
}

type Case = [string, number[], number];

const deep: number[] = Array.from({ length: 100000 }, (_, i) => (i < 50000 ? 1 : 0));
const heavy: number[] = Array.from({ length: 100000 }, () => -10000);
heavy[0] = 10000;
heavy[heavy.length - 1] = 0;

const cases: Case[] = [
  ["example 1: inner box weight counts", [10, -3, 4, -6, 0, 0], 2],
  ["example 2: ties and separate boxes", [5, -5, 0, 9, 3, 0, 2, -4, 0, 0], 1],
  ["example 3: gift added after inner boxes", [7, 1, 1, 1, 0, 0, 0, -5, 0], 2],
  ["edge: single empty box", [4, 0], 0],
  ["edge: gifts before and after an inner box", [6, -2, 3, -1, 0, -1, 0], 1],
  ["edge: 50000 nested boxes", deep, 49998],
  ["edge: 99998 heavy gifts in one box", heavy, 1],
];

for (const [name, log, expected] of cases) {
  const actual = countOverstuffed([...log]);
  const status = actual === expected ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
