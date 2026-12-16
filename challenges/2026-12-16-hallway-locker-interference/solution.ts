const MOD = 1_000_000_007;

function totalInterference(codes: number[], k: number): number {
  // Return the sum of codes[i] XOR codes[j] over all pairs i < j with
  // j - i <= k, modulo 10^9 + 7.
  // TODO: implement
  return 0;
}

type Case = [string, number[], number, number];

const full = 2 ** 30 - 1;
const alternating = Array.from({ length: 100000 }, (_, i) => (i % 2 === 0 ? 0 : full));

const cases: Case[] = [
  ["example 1: only pairs within 2 positions", [4, 7, 1, 4], 2, 22],
  ["example 2: identical codes", [9, 9, 9], 2, 0],
  ["example 3: k larger than the row", [1, 2, 3, 4, 5], 10, 42],
  ["edge: single locker", [6], 1, 0],
  ["edge: same-parity distances cancel", [0, 8, 0, 8, 0], 3, 48],
  ["edge: 100000 alternating, neighbors only", alternating, 1, 107806566],
  ["edge: 100000 alternating, all pairs (needs modulo)", alternating, 100000, 709518234],
];

for (const [name, codes, k, expected] of cases) {
  const actual = totalInterference(codes, k);
  const status = actual === expected ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
