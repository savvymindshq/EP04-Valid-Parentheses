package validparentheses

import (
	"encoding/json"
	"math/rand"
	"os"
	"strings"
	"testing"
)

const six = "()[]{}"

type testCase struct {
	Name     string `json:"name"`
	Text     string `json:"text"`
	Expected bool   `json:"expected"`
}

var approaches = map[string]func(string) bool{"deletePairs": DeletePairs, "stack": MatchWithStack}

func check(t *testing.T, want bool, s string) {
	t.Helper()
	for name, f := range approaches {
		if got := f(s); got != want {
			t.Fatalf("%s: want %v, got %v (%d characters)", name, want, got, len(s))
		}
	}
}

func TestSharedCases(t *testing.T) {
	raw, err := os.ReadFile("../cases/cases.json")
	if err != nil {
		t.Fatal(err)
	}
	var doc struct {
		Cases []testCase `json:"cases"`
	}
	if err := json.Unmarshal(raw, &doc); err != nil {
		t.Fatal(err)
	}
	if len(doc.Cases) == 0 {
		t.Fatal("no cases")
	}
	for _, c := range doc.Cases {
		for name, f := range approaches {
			t.Run(name+"/"+c.Name, func(t *testing.T) {
				if got := f(c.Text); got != c.Expected {
					t.Fatalf("want %v, got %v", c.Expected, got)
				}
			})
		}
	}
}

// 335,923 strings, 157 of them valid.
func TestEveryStringOfLength0To7(t *testing.T) {
	all, valid, total := 0, 0, 1
	for n := 0; n <= 7; n++ {
		text := make([]byte, n)
		for code := 0; code < total; code++ {
			for k, c := 0, code; k < n; k, c = k+1, c/6 {
				text[k] = six[c%6]
			}
			s := string(text)
			stack := MatchWithStack(s)
			if stack != DeletePairs(s) {
				t.Fatalf("mismatch on %q", s)
			}
			if stack {
				valid++
			}
			all++
		}
		total *= 6
	}
	if all != 335_923 || valid != 157 {
		t.Fatalf("strings = %d, valid = %d", all, valid)
	}
}

func TestTenThousandLevelsDeep(t *testing.T) {
	open, closed := strings.Repeat("(", 10_000), strings.Repeat(")", 10_000)
	check(t, true, open+closed)
	check(t, false, open+closed[1:])
	check(t, false, open+closed+")")
	check(t, false, open+"]"+closed[1:])
}

func TestRandomStringsAgree(t *testing.T) {
	rng := rand.New(rand.NewSource(20261223))
	for k := 0; k < 100_000; k++ {
		text := make([]byte, rng.Intn(41))
		for x := range text {
			text[x] = six[rng.Intn(6)]
		}
		if s := string(text); DeletePairs(s) != MatchWithStack(s) {
			t.Fatalf("mismatch on %q", s)
		}
	}
}

// randomValid opens or closes at random until every pair is placed.
func randomValid(rng *rand.Rand, pairs int) []byte {
	var text, closers []byte
	for left := pairs; left > 0 || len(closers) > 0; {
		if len(closers) == 0 || (left > 0 && rng.Intn(2) == 0) {
			kind := 2 * rng.Intn(3)
			text = append(text, six[kind])
			closers = append(closers, six[kind+1])
			left--
		} else {
			text = append(text, closers[len(closers)-1])
			closers = closers[:len(closers)-1]
		}
	}
	return text
}

func TestRandomValidStringBreaksWhenOneCharacterChanges(t *testing.T) {
	rng := rand.New(rand.NewSource(20261224))
	for k := 0; k < 10_000; k++ {
		text := randomValid(rng, 1+rng.Intn(100))
		check(t, true, string(text))
		at := rng.Intn(len(text))
		old := strings.IndexByte(six, text[at])
		text[at] = six[(old+1+rng.Intn(5))%6]
		check(t, false, string(text))
	}
}
