function bestTrio(m: number, tubes: number[], cheers: number[]): number {
    // TODO: implement
    return 0;
}

const bigN = 200000;
// Every show but the last two uses tube 0, so any trio must include both of them.
const bigTubes: number[] = [];
const bigCheers: number[] = [];
for (let i = 0; i < bigN - 2; i++) {
    bigTubes.push((2 * i + 1) % 16384);
    bigCheers.push(i + 1);
}
bigTubes.push(4096, 8192);
bigCheers.push(1000000000, 1000000000);

const tests: Array<[string, number, number[], number[], number]> = [
    ["example 1", 5, [7, 24, 1, 6, 8], [10, 9, 4, 5, 6], 18],
    ["example 2: only duets fit", 4, [3, 5, 6, 8], [10, 20, 30, 40], -1],
    ["example 3: identical masks clash", 6, [1, 2, 2, 4, 56], [5, 8, 8, 1, 3], 16],
    ["edge: fewer than three shows", 2, [1, 2], [5, 6], -1],
    ["edge: m = 14, answer above 32 bits", 14, [16383, 1, 8192, 8190], [1000000000, 1000000000, 1000000000, 1000000000], 3000000000],
    ["large: 200000 shows, m = 14", 14, bigTubes, bigCheers, 2000198656],
];

for (const [name, m, tubes, cheers, expected] of tests) {
    const actual = bestTrio(m, [...tubes], [...cheers]);
    const status = actual === expected ? "PASS" : "FAIL";
    console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
