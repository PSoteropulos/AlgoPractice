function countCleanRuns(designs: number[], k: number): number {
    // TODO: implement
    return -1;
}

const bigN = 200000;
const half = bigN / 2;
const oneDesign: number[] = new Array(bigN).fill(5);
const manyDesigns: number[] = [];
for (let i = 0; i < bigN; i++) manyDesigns.push((i % half) + 1);

const tests: Array<[string, number[], number, number]> = [
    ["example 1", [4, 4, 7, 7, 4, 4], 2, 7],
    ["example 2", [1, 2, 1, 2, 2, 1, 1], 3, 2],
    ["example 3: one design never fills a box", [6, 1, 6, 1, 6], 3, 0],
    ["edge: k = 1, every run is clean", [9, 1000000000, 9], 1, 6],
    ["edge: 1 ^ 2 ^ 3 == 0 but nothing pairs up", [1, 2, 3], 2, 0],
    ["large: one design, answer above 32 bits", oneDesign, 2, 10000000000],
    ["large: 100000 designs, each twice", manyDesigns, 2, 1],
];

for (const [name, designs, k, expected] of tests) {
    const actual = countCleanRuns([...designs], k);
    const status = actual === expected ? "PASS" : "FAIL";
    console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
