function rejectedClues(n: number, clues: number[][]): number[] {
  // TODO: implement
  return [];
}

type Case = [string, number, number[][], number[]];

const cases: Case[] = [
  ["example 1", 4, [[0, 1, 1], [1, 2, 1], [0, 2, 0], [2, 3, 1], [0, 3, 0]], [4]],
  ["example 2: rejected clue is forgotten", 3, [[0, 1, 1], [1, 2, 1], [2, 0, 1], [0, 2, 0]], [2]],
  [
    "example 3: self-referencing and repeated clues",
    5,
    [[3, 3, 1], [0, 4, 0], [4, 0, 1], [1, 2, 1], [2, 1, 1], [3, 3, 0]],
    [0, 2],
  ],
  ["edge: no clues at all", 3, [], []],
  ["edge: contradiction right after a same-team clue", 3, [[0, 1, 0], [0, 1, 1], [1, 2, 1], [0, 2, 1]], [1]],
  [
    "edge: parity carried across merged groups",
    6,
    [[0, 1, 1], [2, 3, 1], [4, 5, 0], [1, 3, 0], [0, 2, 0], [5, 0, 1], [4, 1, 1], [2, 5, 0]],
    [6, 7],
  ],
];

for (const [name, n, clues, expected] of cases) {
  const actual = rejectedClues(n, clues.map((c) => [...c]));
  const status =
    JSON.stringify(actual) === JSON.stringify(expected) ? "PASS" : "FAIL";
  console.log(
    `[${status}] ${name}: expected=${JSON.stringify(expected)} actual=${JSON.stringify(actual)}`,
  );
}
