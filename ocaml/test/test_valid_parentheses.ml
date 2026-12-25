open Support
open Support.Minijson

let delete_pairs = Valid_parentheses.delete_pairs
let match_with_stack = Valid_parentheses.match_with_stack
let approaches = [ ("deletePairs", delete_pairs); ("stack", match_with_stack) ]
let six = "()[]{}"

let both name expected s =
  List.iter (fun (approach, f) -> Check.check (approach ^ "/" ^ name) (f s = expected)) approaches

let shared_cases () =
  parse_file (find_up "cases/cases.json")
  |> member "cases" |> to_list
  |> List.iter (fun c ->
         both (to_string (member "name" c)) (to_bool (member "expected" c))
           (to_string (member "text" c)))

(* Every string of length 0 to 7 over the six characters: 335,923 strings, 157 of them valid. *)
let every_short_string () =
  let strings = ref 0 and valid = ref 0 in
  for n = 0 to 7 do
    let text = Bytes.make n '(' in
    let total = int_of_float (6.0 ** float_of_int n) in
    for code = 0 to total - 1 do
      let c = ref code in
      for k = 0 to n - 1 do
        Bytes.set text k six.[!c mod 6];
        c := !c / 6
      done;
      let s = Bytes.to_string text in
      let stack = match_with_stack s in
      if stack then incr valid;
      Check.check "delete pairs = stack" (stack = delete_pairs s);
      incr strings
    done
  done;
  Check.check "335,923 strings" (!strings = 335_923);
  Check.check "157 valid" (!valid = 157)

let ten_thousand_levels_deep () =
  let opened = String.make 10_000 '(' and closed = String.make 10_000 ')' in
  let one_less = String.make 9_999 ')' in
  both "deep" true (opened ^ closed);
  both "deep, one closer missing" false (opened ^ one_less);
  both "deep, one closer too many" false (opened ^ closed ^ ")");
  both "deep, wrong kind in the middle" false (opened ^ "]" ^ one_less)

(* Open or close at random until every pair is placed. *)
let random_valid pairs =
  let b = Buffer.create (2 * pairs) in
  let rec go left closers =
    match closers with
    | [] when left = 0 -> ()
    | top :: rest when left = 0 || Random.bool () ->
        Buffer.add_char b top;
        go left rest
    | _ ->
        let kind = 2 * Random.int 3 in
        Buffer.add_char b six.[kind];
        go (left - 1) (six.[kind + 1] :: closers)
  in
  go pairs [];
  Buffer.contents b

let random_strings_agree () =
  Random.init 20261223;
  for _ = 1 to 100_000 do
    let s = String.init (Random.int 41) (fun _ -> six.[Random.int 6]) in
    Check.check "random strings agree" (delete_pairs s = match_with_stack s)
  done

let one_changed_character () =
  Random.init 20261224;
  for _ = 1 to 10_000 do
    let s = random_valid (1 + Random.int 100) in
    both "random valid" true s;
    let at = Random.int (String.length s) in
    let shift = 1 + Random.int 5 in
    let changed = six.[(String.index six s.[at] + shift) mod 6] in
    both "one character changed" false (String.mapi (fun i c -> if i = at then changed else c) s)
  done

let () =
  shared_cases ();
  every_short_string ();
  ten_thousand_levels_deep ();
  random_strings_agree ();
  one_changed_character ();
  Check.finish ()
