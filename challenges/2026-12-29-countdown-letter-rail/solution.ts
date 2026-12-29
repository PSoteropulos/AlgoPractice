function fewestMoves(start: string, messages: string[]): number {
    // TODO: implement
    return -1;
}

const longRun = "a".repeat(99999);

const tests: Array<[string, string, string[], number]> = [
    ["example 1", "", ["snow", "snack", "sale"], 15],
    ["example 2: shared tiles stay on the rail", "party", ["parade", "part", "park"], 7],
    ["example 3: already shown", "cheers", ["cheers"], 0],
    ["edge: messages passed on the way down", "abcd", ["a", "abc", "ab"], 3],
    ["edge: longest message is not the best finish", "winter", ["winters", "ball"], 12],
    ["large: long strings that differ in the last tile", longRun + "a", [longRun + "b"], 2],
];

for (const [name, start, messages, expected] of tests) {
    const actual = fewestMoves(start, [...messages]);
    const status = actual === expected ? "PASS" : "FAIL";
    console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
