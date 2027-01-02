function fewestPushes(pond: string[]): number {
    // TODO: implement
    return 0;
}

// Every push moves one square, so the sled has to cross the grid step by step.
const drifts: string[] = [];
for (let r = 0; r < 200; r++) {
    drifts.push("*".repeat(200));
}
drifts[0] = "S" + "*".repeat(199);
drifts[199] = "*".repeat(199) + "C";

// One long winding corridor: even rows are open, odd rows have a single gap.
const corridor: string[] = [];
for (let r = 0; r < 199; r++) {
    if (r % 2 === 0) {
        corridor.push(".".repeat(200));
    } else if (r % 4 === 1) {
        corridor.push("#".repeat(199) + ".");
    } else {
        corridor.push("." + "#".repeat(199));
    }
}
corridor[0] = "S" + ".".repeat(199);
corridor[198] = "C" + ".".repeat(199);

const tests: Array<[string, string[], number]> = [
    ["example 1", ["S..OC", "..*..", "#...."], 4],
    ["example 2: sliding across C does not count", ["S.C..", ".....", "..*.."], 3],
    ["example 3: only corners are reachable", ["S...", "..C.", "...."], -1],
    ["edge: C is adjacent but water lies beyond", ["SCO"], -1],
    ["edge: single column", ["S", "*", ".", "C"], 2],
    ["large: 200 x 200 snowdrifts", drifts, 398],
    ["large: 199 x 200 winding corridor", corridor, 199],
];

for (const [name, pond, expected] of tests) {
    const actual = fewestPushes([...pond]);
    const status = actual === expected ? "PASS" : "FAIL";
    console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
