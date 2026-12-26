// Return how many different strings of all the pieces form a valid loop.
function countTrainLoops(straight: number, left: number, right: number): number {
  // TODO: implement
  return -1;
}

type Case = [string, number, number, number, number];

const cases: Case[] = [
  ["example 1: ring with repeated strings", 2, 4, 0, 3],
  ["example 2: one inward corner", 2, 5, 1, 8],
  ["example 3: closes only by reusing a cell", 0, 4, 4, 0],
  ["edge: single straight piece", 1, 0, 0, 0],
  ["edge: smallest loop, clockwise", 0, 0, 4, 1],
  ["edge: odd number of pieces", 3, 4, 0, 0],
  ["edge: curves only", 0, 8, 4, 3],
  ["edge: 18 pieces", 6, 8, 4, 25506],
];

for (const [name, straight, left, right, expected] of cases) {
  const actual = countTrainLoops(straight, left, right);
  const status = actual === expected ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
