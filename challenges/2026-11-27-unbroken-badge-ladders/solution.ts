function countUnbrokenCodes(codes: string[]): number {
    // TODO: implement
    return -1;
}

// ---- self-check ----
const tallLadder: string[] = [];
for (let k = 1; k <= 30; k++) tallLadder.push("a".repeat(k));
for (let k = 2; k <= 30; k++) tallLadder.push("b".repeat(k));

const tests: Array<[string, string[], number]> = [
    ["example 1", ["a", "ab", "abc", "bcd", "abd", "bc", "x", "xyz"], 5],
    ["example 2", ["go", "g", "go", "gone", "gon", "g"], 4],
    ["example 3", ["abc", "bcd"], 0],
    ["extra: single letter", ["z"], 1],
    ["extra: gap in the middle", ["m", "mo", "moon", "moonlit", "mood"], 2],
    ["extra: tall ladder plus orphan branch", tallLadder, 30],
];

for (const [name, codes, expected] of tests) {
    const got = countUnbrokenCodes([...codes]);
    console.log(`${got === expected ? "PASS" : "FAIL"} ${name}: expected=${expected} got=${got}`);
}
