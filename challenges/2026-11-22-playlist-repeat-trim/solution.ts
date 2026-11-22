function minTrimLength(songs: number[], cap: number): number {
    // TODO: implement
    return -1;
}

const big: number[] = new Array(100000).fill(1000000000);

const tests: Array<[string, number[], number, number]> = [
    ["example 1", [4, 2, 4, 3, 4, 2], 1, 3],
    ["example 2", [1, 2, 3, 1, 2], 2, 0],
    ["example 3", [2, 1, 2, 3, 1, 2, 1], 1, 5],
    ["extra: single song", [9], 1, 0],
    ["extra: one artist repeated", [5, 5, 5, 5], 1, 3],
    ["extra: short block in the middle", [1, 2, 1, 3, 1, 2, 3, 3], 2, 2],
    ["extra: large IDs", [1000000000, 7, 1000000000], 1, 1],
    ["extra: 10^5 copies of one artist", big, 1, 99999],
];

for (const [name, songs, cap, expected] of tests) {
    const got = minTrimLength(songs, cap);
    console.log(`${got === expected ? "PASS" : "FAIL"} ${name}: expected=${expected} got=${got}`);
}
