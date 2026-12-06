function minPumpRate(capacity: number, initial: number, demand: number[]): number {
  // TODO: implement
  return 0;
}

type Case = [string, number, number, number[], number];

const N = 100000;
const alternatingSmall: number[] = Array.from({ length: N }, (_, i) => (i % 2 === 0 ? 0 : 10));
const alternatingLarge: number[] = Array.from({ length: N }, (_, i) => (i % 2 === 0 ? 1e9 : 0));
const allFull: number[] = new Array(N).fill(1e9);

const cases: Case[] = [
  ["example 1", 10, 2, [5, 3, 8, 2], 5],
  ["example 2: spill forces a higher rate", 8, 0, [0, 0, 0, 7, 7], 6],
  ["example 3: one hour exceeds capacity", 5, 5, [1, 6], -1],
  ["extra: initial water is enough, rate 0", 10, 9, [3, 0, 4, 2], 0],
  ["extra: single hour, nothing used", 1, 0, [0], 0],
  ["extra: 100000 hours alternating 0 and 10, capacity 10", 10, 0, alternatingSmall, 5],
  ["extra: 100000 hours, large values", 1e9, 1e9, alternatingLarge, 500000000],
  ["extra: 100000 hours each needing a full tank", 1e9, 0, allFull, 1e9],
];

for (const [name, capacity, initial, demand, expected] of cases) {
  const actual = minPumpRate(capacity, initial, [...demand]);
  const status = actual === expected ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
