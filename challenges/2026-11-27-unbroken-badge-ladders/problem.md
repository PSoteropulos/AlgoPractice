# Unbroken Badge Ladders

**Difficulty:** Easy
**Topic:** Tries

## Description

A scouting app records every badge code a troop has ever been awarded. A badge
code is a non-empty string of lowercase English letters, and the log may
contain the same code more than once.

Badges are earned in ladders: a longer code is meant to be earned only after
every shorter code that it starts with. A code `c` is called **unbroken** if
**every** non-empty prefix of `c` (lengths `1, 2, ..., len(c)`, which includes
`c` itself) appears somewhere in the log.

For example, `"tie"` is unbroken only if `"t"`, `"ti"`, and `"tie"` are all in
the log. If `"ti"` is missing, then `"tie"` is broken, even though `"t"` and
`"tie"` are present.

Given the log `codes`, return the number of **distinct** unbroken codes in it.
A code that appears several times in the log is counted at most once.

## Examples

**Example 1**

```
Input:  codes = ["a","ab","abc","bcd","abd","bc","x","xyz"]
Output: 5
```
Explanation: `"a"`, `"ab"`, `"abc"`, `"abd"` and `"x"` are unbroken.
`"bc"` and `"bcd"` are broken because `"b"` is not in the log, and `"xyz"` is
broken because `"xy"` is not in the log.

**Example 2**

```
Input:  codes = ["go","g","go","gone","gon","g"]
Output: 4
```
Explanation: the distinct codes are `"g"`, `"go"`, `"gon"` and `"gone"`, and
each of them has all of its prefixes in the log. The duplicate entries of
`"g"` and `"go"` are only counted once.

**Example 3**

```
Input:  codes = ["abc","bcd"]
Output: 0
```
Explanation: no single-letter code is in the log, so no code can be unbroken.

## Constraints

- `1 <= codes.length <= 10000`
- `1 <= codes[i].length <= 30`
- `codes[i]` consists only of lowercase English letters.

## Follow-up

Instead of a count, return the **longest** unbroken code (break ties by the
lexicographically smallest one, and return `""` if there is none). Can you do
it with a single traversal of the trie?
