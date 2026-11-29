function minStampPurchases(stamps: number[], shop: number[], target: number): number {
    // TODO: implement
    return -1;
}

// ---- self-check ----
const tests: Array<[string, number[], number[], number, number]> = [
    ["example 1", [1, 3], [2, 5], 10, 2],
    ["example 2", [], [1, 4], 20, 8],
    ["example 3", [2, 6], [3], 5, -1],
    ["extra: drawer already enough", [1, 2, 4], [7], 7, 0],
    ["extra: drawer stamp too big", [5], [1], 1, 1],
    ["extra: large target", [], [1, 3], 1000000000, 333333335],
];

for (const [name, stamps, shop, target, expected] of tests) {
    const got = minStampPurchases([...stamps], [...shop], target);
    console.log(`${got === expected ? "PASS" : "FAIL"} ${name}: expected=${expected} got=${got}`);
}
