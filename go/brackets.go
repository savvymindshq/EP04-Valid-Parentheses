// Package validparentheses: a string of ( ) [ ] { } is valid when every
// opener is closed by the same kind, in the right order, and nothing is
// left over.
package validparentheses

import "strings"

// DeletePairs deletes "()", "[]" and "{}" until nothing changes:
// O(n^2) time in the worst case, O(n) space.
func DeletePairs(s string) bool {
	for {
		before := len(s)
		s = strings.ReplaceAll(s, "()", "")
		s = strings.ReplaceAll(s, "[]", "")
		s = strings.ReplaceAll(s, "{}", "")
		if len(s) == before {
			return len(s) == 0
		}
	}
}

// MatchWithStack makes one pass; the stack holds the closers we are
// waiting for: O(n) time, O(n) space.
func MatchWithStack(s string) bool {
	var waiting []rune
	for _, c := range s {
		switch c {
		case '(':
			waiting = append(waiting, ')')
		case '[':
			waiting = append(waiting, ']')
		case '{':
			waiting = append(waiting, '}')
		default:
			top := len(waiting) - 1
			if top < 0 || waiting[top] != c {
				return false
			}
			waiting = waiting[:top]
		}
	}
	return len(waiting) == 0
}
