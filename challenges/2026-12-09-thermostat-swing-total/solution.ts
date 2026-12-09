function totalSwing(readings: number[]): number {
  // TODO: implement
  return 0;
}

type Case = [string, number[], number];

const N = 100000;
const sawtooth: number[] = Array.from({ length: N }, (_, i) => (i % 2 === 0 ? 0 : 10000));
const ramps: number[] = Array.from({ length: N }, (_, i) => i % 10001);

const cases: Case[] = [
  ["example 1", [3, 1, 4], 8],
  ["example 2: repeated readings", [9, 7, 7, 3], 18],
  ["example 3: all equal", [5, 5, 5], 0],
  ["extra: single reading", [42], 0],
  ["extra: strictly increasing", [1, 2, 3, 4, 5], 20],
  ["extra: alternating with ties", [6, 1, 6, 1, 6], 50],
  ["extra: 100000 readings, 0/10000 sawtooth", sawtooth, 49999500000000],
  ["extra: 100000 readings, repeating ramps", ramps, 46666666649880],
];

for (const [name, readings, expected] of cases) {
  const actual = totalSwing([...readings]);
  const status = actual === expected ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
