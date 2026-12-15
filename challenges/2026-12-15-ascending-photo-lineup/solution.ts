class ListNode {
  val: number;
  next: ListNode | null;
  constructor(val: number = 0, next: ListNode | null = null) {
    this.val = val;
    this.next = next;
  }
}

function ascendingLineup(head: ListNode | null): ListNode | null {
  // TODO: implement
  return head;
}

function build(values: number[]): [ListNode | null, ListNode[]] {
  const nodes = values.map((v) => new ListNode(v));
  for (let i = 0; i + 1 < nodes.length; i++) nodes[i].next = nodes[i + 1];
  return [nodes.length > 0 ? nodes[0] : null, nodes];
}

function collect(head: ListNode | null, limit: number): ListNode[] {
  const out: ListNode[] = [];
  while (head !== null && out.length <= limit) {
    out.push(head);
    head = head.next;
  }
  return out;
}

function show(values: number[]): string {
  return values.length <= 12 ? `[${values.join(", ")}]` : `<${values.length} values>`;
}

type Case = [string, number[], number[]];

const longRising = Array.from({ length: 100000 }, (_, i) => i + 1);

const cases: Case[] = [
  ["example 1: dips are removed, ties stay", [150, 160, 155, 170, 165, 170], [150, 160, 170, 170]],
  ["example 2: strictly decreasing line", [180, 170, 160], [180]],
  ["example 3: compare with last who stayed", [5, 1, 2, 3, 4, 6], [5, 6]],
  ["edge: empty line", [], []],
  ["edge: single person", [7], [7]],
  ["edge: all equal heights", [4, 4, 4, 4], [4, 4, 4, 4]],
  ["edge: tall last person after many dips", [9, 3, 8, 2, 7, 1, 9, 10, 9], [9, 9, 10]],
  ["edge: 100000 already rising", longRising, longRising],
];

for (const [name, values, expected] of cases) {
  const [head, originals] = build(values);
  const originalSet = new Set<ListNode>(originals);
  const resultNodes = collect(ascendingLineup(head), values.length);
  const actual = resultNodes.map((n) => n.val);
  const reused = resultNodes.every((n) => originalSet.has(n));
  const ok = reused && actual.length === expected.length && actual.every((v, i) => v === expected[i]);
  const status = ok ? "PASS" : "FAIL";
  const note = reused ? "" : " (new nodes created)";
  console.log(`[${status}] ${name}: expected=${show(expected)} actual=${show(actual)}${note}`);
}
