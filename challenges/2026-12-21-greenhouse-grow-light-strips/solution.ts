// Return the largest possible minimum light level across all trays after
// mounting at most k strips, each covering exactly w consecutive trays.
// (All values fit safely in a JS number: the answer is at most 2 * 10^9.)
function maxMinLight(light: number[], w: number, k: number): number {
  // TODO: implement
  return -1;
}

type Case = [string, number[], number, number, number];

const bigN = 99999;
const uniform: number[] = Array.from({ length: bigN }, () => 1_000_000_000);
const mixed: number[] = Array.from({ length: 100000 }, (_, i) => (i * 7919) % 1000003);

const cases: Case[] = [
  ["example 1: two separate dim trays", [2, 1, 4, 1, 3], 2, 4, 3],
  ["example 2: strips cannot hang off the end", [5, 5, 0], 2, 4, 4],
  ["example 3: one strip covers the whole bench", [3, 3, 3, 3], 4, 2, 5],
  ["edge: no strips at all", [7, 1, 9], 2, 0, 1],
  ["edge: single tray, huge k", [0], 1, 1_000_000_000, 1_000_000_000],
  ["edge: w = 1, level the row", [1, 2, 3], 1, 3, 3],
  ["edge: 99999 bright trays, w = 3 (answer > 2^31)", uniform, 3, 1_000_000_000, 1_000_030_000],
  ["edge: 100000 mixed trays, w = 500", mixed, 500, 1_000_000_000, 5_042_973],
];

for (const [name, light, w, k, expected] of cases) {
  const actual = maxMinLight([...light], w, k);
  const status = actual === expected ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
