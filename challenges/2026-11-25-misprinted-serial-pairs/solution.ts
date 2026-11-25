function countOneOffPairs(codes: string[]): number {
    // TODO: implement
    return -1;
}

const tests: Array<[string, string[], number]> = [
    ["example 1", ["abc", "abd", "xbc", "abc"], 4],
    ["example 2", ["k9", "k9", "k9"], 0],
    ["example 3", ["aaaa", "aaab", "aaba", "abaa", "baaa", "bbbb"], 4],
    ["extra: single code has no pairs", ["z7q"], 0],
    ["extra: length-1 codes (every distinct pair is one-off)", ["a", "b", "a", "c"], 5],
    ["extra: duplicate copies each pair separately", ["ab", "ac", "ab", "ac", "bc"], 6],
];

for (const [name, codes, expected] of tests) {
    const got = countOneOffPairs(codes);
    console.log(`${got === expected ? "PASS" : "FAIL"} ${name}: expected=${expected} got=${got}`);
}
