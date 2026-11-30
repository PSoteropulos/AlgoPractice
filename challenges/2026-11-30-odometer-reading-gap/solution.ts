class ListNode {
  val: number;
  next: ListNode | null;
  constructor(val: number = 0, next: ListNode | null = null) {
    this.val = val;
    this.next = next;
  }
}

function buildList(values: number[]): ListNode | null {
  const dummy = new ListNode();
  let cur = dummy;
  for (const v of values) {
    cur.next = new ListNode(v);
    cur = cur.next;
  }
  return dummy.next;
}

// `limit` guards against accidental cycles in the returned list.
function toList(head: ListNode | null, limit: number): number[] {
  const result: number[] = [];
  let node = head;
  while (node !== null && result.length < limit) {
    result.push(node.val);
    node = node.next;
  }
  return result;
}

function odometerGap(a: ListNode | null, b: ListNode | null): ListNode | null {
  // TODO: implement
  return null;
}

type Case = [string, number[], number[], number[]];

const cases: Case[] = [
  ["example 1", [7, 2, 4, 3], [5, 6, 4], [6, 6, 7, 9]],
  ["example 2: b larger, leading zeros dropped", [9, 9, 9], [1, 0, 0, 0], [1]],
  ["example 3: equal readings", [4, 0, 2], [4, 0, 2], [0]],
  ["edge: zero minus a number", [0], [1, 2, 3], [1, 2, 3]],
  ["edge: same length, b larger, top digits cancel", [5, 3, 1, 0], [5, 3, 2, 0], [1, 0]],
  ["edge: long borrow chain", [1, ...new Array(20).fill(0)], [1], new Array(20).fill(9)],
];

for (const [name, aVals, bVals, expected] of cases) {
  const result = odometerGap(buildList(aVals), buildList(bVals));
  const actual = toList(result, aVals.length + bVals.length + 2);
  const status =
    JSON.stringify(actual) === JSON.stringify(expected) ? "PASS" : "FAIL";
  console.log(
    `[${status}] ${name}: expected=${JSON.stringify(expected)} actual=${JSON.stringify(actual)}`,
  );
}
