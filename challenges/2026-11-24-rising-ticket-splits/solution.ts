function risingSplits(s: string): string[][] {
    // TODO: implement
    return [["?"]];
}

const tests: Array<[string, string, string[][]]> = [
    ["example 1", "1234", [["1", "2", "3", "4"], ["1", "2", "34"], ["1", "234"], ["12", "34"]]],
    ["example 2", "10203", [["10", "203"]]],
    ["example 3", "11111", [["1", "1111"], ["11", "111"]]],
    ["extra: single digit cannot be split", "9", []],
    ["extra: lone zero is a valid first piece", "01", [["0", "1"]]],
    ["extra: leading zeros block every split", "0012", []],
    ["extra: repeated block", "100100100", [["100", "100100"]]],
];

for (const [name, s, expected] of tests) {
    const got = risingSplits(s);
    const ok = JSON.stringify(got) === JSON.stringify(expected);
    console.log(`${ok ? "PASS" : "FAIL"} ${name}: expected=${JSON.stringify(expected)} got=${JSON.stringify(got)}`);
}
