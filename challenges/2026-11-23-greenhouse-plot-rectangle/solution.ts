function largestPlotArea(fertility: number[][], threshold: number): number {
    // TODO: implement
    return -1;
}

const full: number[][] = Array.from({ length: 200 }, () => new Array(200).fill(10000));
const checker: number[][] = Array.from({ length: 5 }, (_, r) =>
    Array.from({ length: 6 }, (_, c) => (r + c) % 2),
);

const tests: Array<[string, number[][], number, number]> = [
    ["example 1", [[5, 3, 1, 4], [4, 6, 7, 3], [2, 5, 8, 9]], 3, 6],
    ["example 2", [[2, 7], [9, 1]], 10, 0],
    ["example 3", [[4, 4, 4, 4, 0, 4], [0, 4, 4, 4, 4, 4], [4, 4, 4, 4, 4, 0]], 4, 9],
    ["extra: single cell passes", [[7]], 7, 1],
    ["extra: single cell fails", [[6]], 7, 0],
    ["extra: threshold 0 accepts all", [[0, 0, 0], [0, 0, 0]], 0, 6],
    ["extra: checkerboard", checker, 1, 1],
    ["extra: staircase", [[1, 0, 1, 1, 1], [1, 1, 1, 1, 0], [1, 1, 1, 0, 1], [1, 1, 0, 1, 1]], 1, 6],
    ["extra: 200x200 all usable", full, 10000, 40000],
];

for (const [name, grid, threshold, expected] of tests) {
    const got = largestPlotArea(grid, threshold);
    console.log(`${got === expected ? "PASS" : "FAIL"} ${name}: expected=${expected} got=${got}`);
}
