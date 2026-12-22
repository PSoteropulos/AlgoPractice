// Return [harmony, moves]: the largest reachable GCD of all ratios, and the
// fewest single-gear moves needed to reach it.
function primeGearShuffle(ratios: number[]): number[] {
  // TODO: implement
  return [];
}

type Case = [string, number[], number[]];

const alternating: number[] = Array.from({ length: 100000 }, (_, i) => (i % 2 === 0 ? 1 : 720720));
const bigPrimes: number[] = Array.from({ length: 100000 }, () => 999983);

const cases: Case[] = [
  ["example 1: swap a 2 and a 3", [4, 9, 6], [6, 2]],
  ["example 2: one box supplies two others", [8, 1, 5, 2], [2, 2]],
  ["example 3: nothing can be shared", [7, 3, 10], [1, 0]],
  ["edge: single gearbox", [360], [360, 0]],
  ["edge: all gearboxes empty", [1, 1], [1, 0]],
  ["edge: leftover gears, repeated prime", [1024, 1, 1], [8, 6]],
  ["edge: 100000 boxes, half of them empty", alternating, [12, 150000]],
  ["edge: 100000 boxes, one large prime each", bigPrimes, [999983, 0]],
];

for (const [name, ratios, expected] of cases) {
  const actual = primeGearShuffle([...ratios]);
  const status = JSON.stringify(actual) === JSON.stringify(expected) ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${JSON.stringify(expected)} actual=${JSON.stringify(actual)}`);
}
