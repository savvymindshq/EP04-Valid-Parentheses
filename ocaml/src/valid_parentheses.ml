(* A string of ( ) [ ] { } is valid when every opener is closed by the same kind, in the right
   order, and nothing is left over. *)

(* The standard library has no replace-all, so this is a small one: a single pass from the left
   that copies everything except each opener directly followed by its closer. *)
let delete_pair opener closer s =
  let n = String.length s in
  let out = Buffer.create n in
  let rec go i =
    if i < n then
      if i + 1 < n && s.[i] = opener && s.[i + 1] = closer then go (i + 2)
      else begin
        Buffer.add_char out s.[i];
        go (i + 1)
      end
  in
  go 0;
  Buffer.contents out

(* Delete "()", "[]" and "{}" until nothing changes: O(n^2) time in the worst case, O(n) space. *)
let rec delete_pairs s =
  let shorter = s |> delete_pair '(' ')' |> delete_pair '[' ']' |> delete_pair '{' '}' in
  if String.length shorter < String.length s then delete_pairs shorter
  else String.length shorter = 0

(* One pass; the list holds the closers we are waiting for: O(n) time, O(n) space. *)
let match_with_stack s =
  let n = String.length s in
  let rec go i waiting =
    if i = n then waiting = []
    else
      match s.[i], waiting with
      | '(', _ -> go (i + 1) (')' :: waiting)
      | '[', _ -> go (i + 1) (']' :: waiting)
      | '{', _ -> go (i + 1) ('}' :: waiting)
      | c, top :: rest when top = c -> go (i + 1) rest
      | _ -> false
  in
  go 0 []
