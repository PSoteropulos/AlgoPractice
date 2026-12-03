// The answer can be as large as 10^18, which is beyond Number's exact
// integer range (2^53), so the result is returned as a bigint.
function kthChimeMoment(periods: number[], k: number): bigint {
  // TODO: implement
  return 0n;
}

const BIG_PRIMES = [
  999999937, 999999929, 999999893, 999999883, 999999797, 999999761,
  999999757, 999999751, 999999739, 999999733, 999999677, 999999667,
];
const SMALL_PRIMES = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37];

type Case = [string, number[], number, bigint];

const cases: Case[] = [
  ["example 1", [4, 6], 5, 16n],
  ["example 2", [3, 5, 7], 10, 18n],
  ["example 3: duplicate and dominated periods", [6, 2, 4, 2], 4, 8n],
  ["edge: single bell, largest possible answer", [1000000000], 1000000000, 1000000000000000000n],
  ["edge: 12 huge primes, subset LCMs overflow 64 bits", BIG_PRIMES, 1000000000, 83333316749998487n],
  ["edge: first 12 primes, many overlapping subsets", SMALL_PRIMES, 1000000000, 1174703002n],
  ["edge: periods share factors pairwise", [10, 15, 6], 1000, 3750n],
];

for (const [name, periods, k, expected] of cases) {
  const actual = kthChimeMoment([...periods], k);
  const status = actual === expected ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
