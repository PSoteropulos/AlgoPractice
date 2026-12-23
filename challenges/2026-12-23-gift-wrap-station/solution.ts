// Return the minimum total minutes to pack every gift in order,
// starting with the counter set up for paper.
function minPackingTime(paper: number[], bag: number[], switchTime: number): number {
  // TODO: implement
  return 0;
}

type Case = [string, number[], number[], number, number];

const n = 100000;
const bigPaper: number[] = Array.from({ length: n }, (_, i) => (i % 2 === 0 ? 10000 : 1));
const bigBag: number[] = Array.from({ length: n }, (_, i) => (i % 2 === 0 ? 1 : 10000));

const cases: Case[] = [
  ["example 1: switch there and back", [4, 9, 8, 3], [6, 2, 3, 7], 3, 18],
  ["example 2: switching never pays off", [5, 5, 5], [3, 4, 4], 5, 15],
  ["example 3: switch pays off over time", [6, 6, 6], [4, 4, 4], 5, 17],
  ["edge: single gift, switch first", [10], [1], 6, 7],
  ["edge: free switching", [3, 8, 2, 9], [5, 1, 7, 4], 0, 10],
  ["edge: stay in bags through a slow gift", [9, 9, 3, 9, 9], [1, 1, 5, 1, 1], 4, 13],
  ["edge: 100000 gifts", bigPaper, bigBag, 10000, 500050000],
];

for (const [name, paper, bag, switchTime, expected] of cases) {
  const actual = minPackingTime([...paper], [...bag], switchTime);
  const status = actual === expected ? "PASS" : "FAIL";
  console.log(`[${status}] ${name}: expected=${expected} actual=${actual}`);
}
