function cheapestCombos(mains: number[], sides: number[], k: number): number[] {
  // TODO: implement
  return [];
}

type Case = [string, number[], number[], number, number[]];

const cases: Case[] = [
  ["example 1", [3, 8, 12], [2, 4, 9], 4, [5, 7, 10, 12]],
  ["example 2: duplicate main prices are separate combos", [5, 1, 1], [2, 6], 3, [3, 3, 7]],
  ["example 3: k exceeds number of combos", [10], [4, 1], 5, [11, 14]],
  ["edge: one main, one side, k = 1", [7], [7], 1, [14]],
  ["edge: every price equal, k = all combos", [2, 2], [3, 3, 3], 6, [5, 5, 5, 5, 5, 5]],
  ["edge: cheap main dominates the first picks", [100, 1], [5, 3, 1, 4, 2], 6, [2, 3, 4, 5, 6, 101]],
];

for (const [name, mains, sides, k, expected] of cases) {
  const actual = cheapestCombos([...mains], [...sides], k);
  const status =
    JSON.stringify(actual) === JSON.stringify(expected) ? "PASS" : "FAIL";
  console.log(
    `[${status}] ${name}: expected=${JSON.stringify(expected)} actual=${JSON.stringify(actual)}`,
  );
}
