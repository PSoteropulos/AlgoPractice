// Return [anaCount, benCount]: how many segments each neighbor shovels
// when Ana works from the west end and Ben from the east end.
function shovelSplit(snow: number[], anaSpeed: number, benSpeed: number): [number, number] {
  // TODO: implement
  return [0, 0];
}

type Case = [string, number[], number, number, [number, number]];

const big: number[] = new Array(100000).fill(10000);
const tenOnesThenTen: number[] = [...new Array(10).fill(1), 10];

const cases: Case[] = [
  ["example 1: equal speeds", [2, 4, 1, 3, 2], 1, 1, [2, 3]],
  ["example 2: Ben twice as fast", [3, 3, 3, 3, 3, 3], 1, 2, [2, 4]],
  ["example 3: last segment tie goes to Ana", [1, 2, 1], 1, 1, [2, 1]],
  ["edge: single segment", [5], 3, 7, [1, 0]],
  ["edge: tie in the middle, then more work", tenOnesThenTen, 1, 2, [7, 4]],
  ["edge: exact tie that floats get wrong", [1, 1, 1, 1, 3], 10, 10, [4, 1]],
  ["edge: 100000 segments, needs 64-bit compare", big, 100, 99, [50251, 49749]],
];

for (const [name, snow, a, b, expected] of cases) {
  const actual = shovelSplit([...snow], a, b);
  const ok = Array.isArray(actual) && actual.length === 2 && actual[0] === expected[0] && actual[1] === expected[1];
  const status = ok ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=[${expected.join(", ")}] actual=[${actual.join(", ")}]`);
}
