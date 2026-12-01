function beaconBlackout(n: number, edges: number[][], sparks: number[], damp: number[]): number[] {
  // TODO: implement
  return [0, 0];
}

type Case = [string, number, number[][], number[], number[], number[]];

const cases: Case[] = [
  ["example 1", 6, [[0, 1], [1, 2], [2, 3], [3, 4], [1, 5]], [0], [], [4, 0]],
  ["example 2", 7, [[0, 1], [1, 2], [2, 3], [3, 4], [4, 5], [5, 6]], [0, 6], [3], [2, 1]],
  ["example 3", 5, [[0, 1], [2, 3]], [4], [1], [0, 4]],
  ["extra: single beacon", 1, [], [0], [], [0, 0]],
  ["extra: damp beacon forces the long way round", 6,
    [[0, 1], [1, 2], [0, 3], [3, 4], [4, 5], [5, 2]], [0], [1], [4, 1]],
];

for (const [name, n, edges, sparks, damp, expected] of cases) {
  const got = beaconBlackout(n, edges.map((e) => [...e]), [...sparks], [...damp]);
  const status = JSON.stringify(got) === JSON.stringify(expected) ? "PASS" : "FAIL";
  console.log(`${status} ${name}: expected=${JSON.stringify(expected)} got=${JSON.stringify(got)}`);
}
