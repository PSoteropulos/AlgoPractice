function criticalTasks(durations: number[], deps: number[][]): number[] {
  // Return the indices of all critical tasks in increasing order, or an
  // empty array if the dependencies contain a cycle.
  // TODO: implement
  return [];
}

type Case = [string, number[], number[][], number[]];

const chainN = 100000;
const chainDurations = Array.from({ length: chainN }, () => 1);
const chainDeps = Array.from({ length: chainN - 2 }, (_, i) => [i, i + 1]); // task 99999 stands alone
const chainExpected = Array.from({ length: chainN - 1 }, (_, i) => i);

const cases: Case[] = [
  ["example 1: one task has slack", [3, 2, 4, 1, 2], [[0, 1], [0, 2], [1, 3], [2, 3], [3, 4]], [0, 2, 3, 4]],
  ["example 2: cycle means no build", [1, 1, 1], [[0, 1], [1, 2], [2, 0]], []],
  ["example 3: two separate critical tasks", [5, 2, 5, 1], [[1, 3]], [0, 2]],
  ["edge: single task", [7], [], [0]],
  ["edge: tied paths are both critical", [1, 2, 2, 1], [[0, 1], [0, 2], [1, 3], [2, 3]], [0, 1, 2, 3]],
  ["edge: duplicate dependency", [2, 3], [[0, 1], [0, 1]], [0, 1]],
  ["edge: cycle in one part only", [1, 1, 1, 1], [[0, 1], [2, 3], [3, 2]], []],
  ["edge: 99999-task chain plus a loner", chainDurations, chainDeps, chainExpected],
];

const show = (xs: number[]): string => (xs.length <= 10 ? `[${xs.join(", ")}]` : `<${xs.length} items>`);

for (const [name, durations, deps, expected] of cases) {
  const actual = criticalTasks(durations, deps);
  const ok = actual.length === expected.length && actual.every((v, i) => v === expected[i]);
  const status = ok ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${show(expected)} actual=${show(actual)}`);
}
