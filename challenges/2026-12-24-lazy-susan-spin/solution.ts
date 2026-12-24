// Return [r, happy]: the smallest spin that makes the most guests happy, and
// how many guests it makes happy.
function lazySusanSpin(want: number[], reach: number[]): number[] {
  // TODO: implement
  return [];
}

type Case = [string, number[], number[], number[]];

const n = 100000;
const shiftedWant: number[] = Array.from({ length: n }, (_, i) => (i + 40000) % n);
const mixedReach: number[] = Array.from({ length: n }, (_, i) => i % 50000);
const allZero: number[] = Array.from({ length: n }, () => 0);
const fullReach: number[] = Array.from({ length: n }, () => n);

const cases: Case[] = [
  ["example 1: spins wrap past zero", [1, 2, 3, 0, 3, 4], [0, 1, 0, 1, 0, 2], [5, 4]],
  ["example 2: tie goes to the smaller spin", [0, 0, 2, 2], [0, 0, 0, 0], [0, 2]],
  ["example 3: some guests reach everything", [3, 3, 3, 4, 3], [0, 2, 1, 0, 9], [4, 4]],
  ["edge: single guest", [0], [0], [0, 1]],
  ["edge: reach meets itself across the table", [0, 3, 1, 3], [2, 0, 0, 0], [0, 2]],
  ["edge: 100000 guests, mixed reaches", shiftedWant, mixedReach, [60000, 100000]],
  ["edge: 100000 guests, reach covers the table", allZero, fullReach, [0, 100000]],
];

for (const [name, want, reach, expected] of cases) {
  const actual = lazySusanSpin([...want], [...reach]);
  const status = JSON.stringify(actual) === JSON.stringify(expected) ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${JSON.stringify(expected)} actual=${JSON.stringify(actual)}`);
}
