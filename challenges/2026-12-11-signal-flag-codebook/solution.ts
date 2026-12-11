function firstBreak(flags: string, words: string[]): number {
  // TODO: implement
  return 0;
}

type Case = [string, string, string[], number];

const cases: Case[] = [
  ["example 1: fully consistent", "ABAC", ["sail", "port", "sail", "dock"], -1],
  ["example 2: flag reused for a new word", "ABBA", ["north", "south", "south", "west"], 3],
  ["example 3: word reused by a new flag", "ABC", ["red", "blue", "red"], 2],
  ["edge: single pair", "Z", ["zulu"], -1],
  ["edge: more words than flags", "AA", ["x", "x", "y"], 2],
  ["edge: more flags than words", "ABAB", ["a", "b", "a"], 3],
  ["edge: break wins over length mismatch", "AAB", ["x", "y"], 1],
  ["edge: two flags, one word", "AB", ["go", "go"], 1],
];

for (const [name, flags, words, expected] of cases) {
  const actual = firstBreak(flags, [...words]);
  const status = actual === expected ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
