import itertools
import json
import random
from pathlib import Path

import pytest

from brackets import delete_pairs, match_with_stack

CASES = json.loads((Path(__file__).parent.parent / "cases" / "cases.json").read_text())["cases"]
APPROACHES = {"deletePairs": delete_pairs, "stack": match_with_stack}
SIX = "()[]{}"


def check(expected: bool, s: str):
    assert delete_pairs(s) is expected
    assert match_with_stack(s) is expected


@pytest.mark.parametrize("approach", APPROACHES)
@pytest.mark.parametrize("case", CASES, ids=[c["name"] for c in CASES])
def test_shared_case(approach, case):
    assert APPROACHES[approach](case["text"]) is case["expected"]


def test_every_string_of_length_0_to_6():
    strings = valid = 0
    for n in range(7):
        for text in itertools.product(SIX, repeat=n):
            s = "".join(text)
            stack = match_with_stack(s)
            assert stack == delete_pairs(s), s
            valid += stack
            strings += 1
    assert (strings, valid) == (55_987, 157)


def test_ten_thousand_levels_deep():
    opened, closed = "(" * 10_000, ")" * 10_000
    check(True, opened + closed)
    check(False, opened + closed[1:])
    check(False, opened + closed + ")")
    check(False, opened + "]" + closed[1:])


def test_random_strings_agree():
    rng = random.Random(20261223)
    for _ in range(20_000):
        s = "".join(rng.choices(SIX, k=rng.randint(0, 40)))
        assert delete_pairs(s) == match_with_stack(s), s


def random_valid(rng: random.Random, pairs: int) -> str:
    """Open or close at random until every pair is placed."""
    text, closers, left = [], [], pairs
    while left or closers:
        if not closers or (left and rng.random() < 0.5):
            kind = 2 * rng.randrange(3)
            text.append(SIX[kind])
            closers.append(SIX[kind + 1])
            left -= 1
        else:
            text.append(closers.pop())
    return "".join(text)


def test_random_valid_string_breaks_when_one_character_changes():
    rng = random.Random(20261224)
    for _ in range(5_000):
        s = random_valid(rng, rng.randint(1, 100))
        check(True, s)
        at = rng.randrange(len(s))
        other = rng.choice(SIX.replace(s[at], ""))
        check(False, s[:at] + other + s[at + 1:])
