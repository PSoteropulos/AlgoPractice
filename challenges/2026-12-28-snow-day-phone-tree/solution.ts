function lastCallMinute(callerOf: number[]): number {
    // TODO: implement
    return -1;
}

const bigN = 100000;
// 0 calls n-1, n-1 calls n-2, ..., 2 calls 1
const backwardChain: number[] = [-1];
for (let i = 1; i < bigN; i++) backwardChain.push((i + 1) % bigN);

const tests: Array<[string, number[], number]> = [
    ["example 1", [-1, 0, 0, 0, 0, 1, 5], 4],
    ["example 2: callers with larger numbers", [-1, 4, 0, 2, 2, 0, 4], 5],
    ["example 3: single family", [-1], 0],
    ["edge: one family calls everyone", [-1, 0, 0, 0, 0, 0], 5],
    ["edge: the last family called has its own list", [-1, 0, 0, 0, 3, 3], 5],
    ["large: backward chain", backwardChain, 99999],
];

for (const [name, callerOf, expected] of tests) {
    const actual = lastCallMinute([...callerOf]);
    const status = actual === expected ? "PASS" : "FAIL";
    console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
