function bestHike(parent: number[], values: number[]): number {
    // TODO: implement
    return -1;
}

const bigN = 100000;
const chainParent: number[] = [-1];
for (let i = 1; i < bigN; i++) chainParent.push(i - 1);
const chainValues: number[] = new Array(bigN).fill(1);
chainValues[50000] = -10000;

const tests: Array<[string, number[], number[], number]> = [
    ["example 1", [-1, 0, 0, 1, 1, 2, 5], [3, -2, 4, -10, 5, -6, 8], 15],
    ["example 2", [-1, 0, 1], [-5, -1, -7], 0],
    ["example 3", [-1, 2, 3, 4, 0], [6, 9, -5, 4, -5], 14],
    ["extra: single positive", [-1], [7], 7],
    ["extra: single negative", [-1], [-3], 0],
    ["extra: skip the bad summit", [-1, 0, 1, 1, 3], [-100, 4, 9, -7, 10], 14],
    ["extra: long chain", chainParent, chainValues, 99999],
];

for (const [name, parent, values, expected] of tests) {
    const got = bestHike(parent, values);
    console.log(`${got === expected ? "PASS" : "FAIL"} ${name}: expected=${expected} got=${got}`);
}
