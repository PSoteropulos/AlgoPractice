function minCorrections(s: string, words: string[]): number {
  // TODO: implement
  return 0;
}

type Case = [string, string, string[], number];

const cases: Case[] = [
  ["example 1: two damaged words", "cqtdig", ["cat", "dog"], 2],
  ["example 2: exact split beats longest match", "abzde", ["abc", "de", "ab", "zde"], 0],
  ["example 3: no valid cut", "hello", ["help", "lo"], -1],
  ["edge: single damaged letter", "a", ["b"], 1],
  ["edge: two damaged letters in one word", "xxt", ["cat"], -1],
  ["edge: reuse short words", "aaaa", ["a", "aa"], 0],
  ["edge: mix of exact and damaged", "meetatdawm", ["meet", "at", "dawn", "dusk"], 1],
];

for (const [name, s, words, expected] of cases) {
  const actual = minCorrections(s, [...words]);
  const status = actual === expected ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
