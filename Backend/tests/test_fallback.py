import json

import pytest

from app.fallback import FallbackHints

AREAS = ["mountain", "jungle", "shrine", "cave", "gate"]


def write(tmp_path, hints, encoding="utf-8"):
    path = tmp_path / "hints.json"
    path.write_text(json.dumps({"hints": hints}), encoding=encoding)
    return path


def test_file_has_one_hint_for_each_area_and_level():
    pairs = [(hint.area, hint.awakening_level) for hint in FallbackHints().hints]
    assert sorted(pairs) == sorted((area, level) for area in AREAS for level in range(4))


def test_missing_level_uses_nearest_level_of_the_same_area(tmp_path):
    hints = [{"area": area, "awakening_level": 0, "text": f"{area} 0"} for area in AREAS]
    hints.append({"area": "cave", "awakening_level": 2, "text": "cave 2"})
    loaded = FallbackHints(write(tmp_path, hints))
    assert loaded.get("cave", 2) == "cave 2"
    assert loaded.get("cave", 3) == "cave 2"
    assert loaded.get("gate", 3) == "gate 0"


def test_missing_area_is_reported(tmp_path):
    with pytest.raises(ValueError, match="cave, gate, jungle, shrine"):
        FallbackHints(write(tmp_path, [{"area": "mountain", "awakening_level": 0, "text": "Hi"}]))


def test_file_saved_by_notepad_still_loads(tmp_path):
    hints = [{"area": area, "awakening_level": 0, "text": "Hi"} for area in AREAS]
    assert FallbackHints(write(tmp_path, hints, "utf-8-sig")).get("cave", 0) == "Hi"
