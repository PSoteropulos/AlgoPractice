function maxSharedMask(skills: number[], k: number): number {
    // TODO: implement
    return -1;
}

// ---- self-check ----
const tests: Array<[string, number[], number, number]> = [
    ["example 1", [12, 13, 7, 15, 4], 2, 13],
    ["example 2", [6, 5, 3, 7], 3, 4],
    ["example 3", [8, 7, 7, 1], 2, 7],
    ["extra: all zeros", [0, 0, 0], 2, 0],
    ["extra: k equals n", [7, 14, 28], 3, 4],
    ["extra: large values", [1000000000, 999999999, 1000000000], 2, 1000000000],
    ["extra: single robot", [5], 1, 5],
];

for (const [name, skills, k, expected] of tests) {
    const got = maxSharedMask([...skills], k);
    console.log(`${got === expected ? "PASS" : "FAIL"} ${name}: expected=${expected} got=${got}`);
}
