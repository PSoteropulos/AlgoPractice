function summarizeStops(floors: number[]): string[] {
  // TODO: implement
  return [];
}

type Case = [string, number[], string[]];

const cases: Case[] = [
  ["example 1", [3, 4, 5, 6, 9, 8, 7], ["3->6", "9->7"]],
  ["example 2: turnaround is not shared", [1, 2, 3, 2, 1, 1, 0], ["1->3", "2->1", "1->0"]],
  ["example 3: basements, repeats and jumps", [-2, -1, 5, 5, 4, 2], ["-2->-1", "5", "5->4", "2"]],
  ["edge: empty log", [], []],
  ["edge: single stop", [7], ["7"]],
  ["edge: zigzag pairs", [4, 5, 4, 5], ["4->5", "4->5"]],
  ["edge: extreme floors", [10000, -10000], ["10000", "-10000"]],
];

for (const [name, floors, expected] of cases) {
  const actual = summarizeStops([...floors]);
  const status =
    JSON.stringify(actual) === JSON.stringify(expected) ? "PASS" : "FAIL";
  console.log(
    `[${status}] ${name}: expected=${JSON.stringify(expected)} actual=${JSON.stringify(actual)}`,
  );
}
