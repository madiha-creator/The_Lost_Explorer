import pytest

AREAS = ["mountain", "jungle", "shrine", "cave", "gate"]


def test_valid_request_returns_hint_and_source(make_client, body):
    reply = make_client().post("/v1/hint", json=body)
    assert reply.status_code == 200
    assert set(reply.json()) == {"hint", "source"}
    assert reply.json()["hint"]
    assert reply.json()["source"] == "ai"


@pytest.mark.parametrize(
    "change",
    [
        {"area": "beach"},
        {"awakening_level": 4},
        {"awakening_level": -1},
        {"question": "a" * 201},
        {"question": "a" * 300},
        {"guide_style": "angry"},
        {"discovered_clues": ["Bad Clue!"]},
        {"discovered_clues": ["a" * 41]},
        {"discovered_clues": ["clue"] * 11},
    ],
)
def test_invalid_request_returns_422(make_client, body, change):
    assert make_client().post("/v1/hint", json=body | change).status_code == 422


@pytest.mark.parametrize(
    "raw",
    [
        # Half of an emoji: happens when a client cuts a long question in the middle.
        '{"area":"shrine","awakening_level":1,"discovered_clues":[],"question":"\\ud83d"}',
        '{"area":"shrine","awakening_level":NaN,"discovered_clues":[]}',
        "not json",
    ],
)
def test_broken_text_returns_422_and_not_a_crash(make_client, raw):
    headers = {"Content-Type": "application/json"}
    assert make_client().post("/v1/hint", content=raw, headers=headers).status_code == 422


@pytest.mark.parametrize("question", ["", None, "a" * 200])
def test_question_is_optional_and_can_be_200_characters(make_client, body, question):
    assert make_client().post("/v1/hint", json=body | {"question": question}).status_code == 200


def test_guide_style_and_question_can_be_left_out(make_client, body):
    del body["guide_style"], body["question"]
    assert make_client().post("/v1/hint", json=body).status_code == 200


@pytest.mark.parametrize("area", AREAS)
@pytest.mark.parametrize("level", range(4))
def test_every_area_and_level_returns_a_hint(make_client, body, area, level):
    reply = make_client().post("/v1/hint", json=body | {"area": area, "awakening_level": level})
    assert reply.status_code == 200
    assert reply.json()["hint"]
