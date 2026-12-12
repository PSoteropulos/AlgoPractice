function minDistrictGap(loads: number[], edges: number[][]): number {
    // TODO: implement
    return -1;
}

const chainN = 99999;
const chainLoads: number[] = new Array(chainN).fill(1);
const chainEdges: number[][] = [];
for (let i = 0; i + 1 < chainN; i++) chainEdges.push([i, i + 1]);

const tests: Array<[string, number[], number[][], number]> = [
    ["example 1", [5, 3, 8, 2, 6, 4], [[0, 1], [0, 2], [1, 3], [1, 4], [2, 5]], 4],
    ["example 2", [7, 7], [[1, 0]], 0],
    ["example 3: unsplittable hub", [1, 10, 1, 1], [[1, 0], [1, 2], [1, 3]], 11],
    ["edge: all zero loads", [0, 0, 0], [[0, 1], [1, 2]], 0],
    ["edge: heavy end, edges reversed and shuffled", [10, 1, 1, 1, 1], [[4, 3], [2, 3], [1, 2], [0, 1]], 6],
    ["edge: long odd chain", chainLoads, chainEdges, 1],
];

for (const [name, loads, edges, expected] of tests) {
    const actual = minDistrictGap([...loads], edges.map((e) => [...e]));
    const status = actual === expected ? "PASS" : "FAIL";
    console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
