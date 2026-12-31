class ListNode {
  val: number;
  next: ListNode | null;

  constructor(val: number = 0, next: ListNode | null = null) {
    this.val = val;
    this.next = next;
  }
}

function loopDuration(head: ListNode | null): number {
  // TODO: implement
  return -1;
}

function build(values: number[], loopTo: number): ListNode[] {
  const nodes = values.map((v) => new ListNode(v));
  for (let i = 0; i + 1 < nodes.length; i++) nodes[i].next = nodes[i + 1];
  if (loopTo >= 0) nodes[nodes.length - 1].next = nodes[loopTo];
  return nodes;
}

function isUnchanged(nodes: ListNode[], values: number[], loopTo: number): boolean {
  return nodes.every((node, i) => {
    const tailNext = loopTo >= 0 ? nodes[loopTo] : null;
    const want = i + 1 < nodes.length ? nodes[i + 1] : tailNext;
    return node.val === values[i] && node.next === want;
  });
}

type Case = [name: string, values: number[], loopTo: number, expected: number];

const big: number[] = new Array(100000).fill(10000);
const cases: Case[] = [
  ["example 1: opening clip is outside the loop", [5, 3, 8, 2], 1, 13],
  ["example 2: no loop", [4, 6, 1], -1, 0],
  ["example 3: equal lengths, different clips", [7, 7, 7, 7, 7], 3, 14],
  ["edge: empty reel", [], -1, 0],
  ["edge: single clip, no loop", [9], -1, 0],
  ["edge: single clip repeats itself", [9], 0, 9],
  ["edge: whole reel loops", [1, 2, 3, 4], 0, 10],
  ["edge: only the last clip repeats", [1, 2, 3, 4], 3, 4],
  ["edge: 100000 clips, all in the loop", big, 0, 1000000000],
  ["edge: 100000 clips, short loop at the end", big, 99997, 30000],
];

for (const [name, values, loopTo, expected] of cases) {
  const nodes = build(values, loopTo);
  const actual = loopDuration(nodes.length > 0 ? nodes[0] : null);
  const unchanged = isUnchanged(nodes, values, loopTo);
  const status = actual === expected && unchanged ? "PASS" : "FAIL";
  const note = unchanged ? "" : " (list was modified)";
  console.log(`[${status}] ${name}: expected=${expected} actual=${actual}${note}`);
}
