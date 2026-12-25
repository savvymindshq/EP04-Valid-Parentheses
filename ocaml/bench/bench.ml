open Support

let approaches =
  [ ("deletePairs", Valid_parentheses.delete_pairs); ("stack", Valid_parentheses.match_with_stack) ]

let () =
  let dir = Sys.argv.(1) and out = Sys.argv.(2) in
  let m = Harness.read_manifest dir in
  let rows = ref [] in
  List.iter
    (fun (approach, f) ->
      List.iter
        (fun name ->
          let j = Harness.load_input dir m name in
          let text = Minijson.(to_string (member "text" j)) in
          let shape = Minijson.(to_string (member "shape" j)) in
          let n = Minijson.(to_int (member "n" j)) in
          let want = Bool.to_int Minijson.(to_bool (member "expected" j)) in
          let call () = Bool.to_int (f text) in
          if String.length text <> n || call () <> want then failwith ("wrong answer on " ^ name);
          let r = Harness.measure approach shape n call m.protocol in
          rows := r :: !rows;
          Printf.printf "ocaml    %-11s %-6s n=%7d median=%14d ns runs=%d\n%!" approach shape n
            r.median_ns r.runs)
        (List.assoc approach m.inputs))
    approaches;
  Harness.write_results out (List.rev !rows)
