// Command bench times both approaches on the shared inputs.
//
//	go build -o bin/bench ./cmd/bench && bin/bench <inputs-dir> <out.json>
package main

import (
	"encoding/json"
	"fmt"
	"os"
	"path/filepath"

	"validparentheses"
)

var approaches = map[string]func(string) bool{
	"deletePairs": validparentheses.DeletePairs,
	"stack":       validparentheses.MatchWithStack,
}

func main() {
	dir, out := os.Args[1], os.Args[2]
	m := readManifest(dir)
	var rows []Row
	for _, approach := range []string{"deletePairs", "stack"} {
		f := approaches[approach]
		for _, name := range m.Inputs[approach] {
			var in struct {
				Shape    string `json:"shape"`
				N        int    `json:"n"`
				Text     string `json:"text"`
				Expected bool   `json:"expected"`
			}
			must(json.Unmarshal(mustRead(filepath.Join(dir, m.Files[name])), &in))
			call := func() int64 {
				if f(in.Text) {
					return 1
				}
				return 0
			}
			if len(in.Text) != in.N || (call() == 1) != in.Expected {
				panic("wrong answer on " + name)
			}
			r := Measure(call, m.Protocol)
			r.Approach, r.Shape, r.N = approach, in.Shape, in.N
			rows = append(rows, r)
			fmt.Printf("go       %-11s %-6s n=%7d median=%14d ns runs=%d\n", approach, in.Shape, in.N, r.MedianNs, r.Runs)
		}
	}
	writeResults(out, rows)
}
