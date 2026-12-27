"""Loads the ready-made hints used when the AI cannot help."""

from pathlib import Path
from typing import get_args

from pydantic import BaseModel, Field

from app.config import BACKEND_DIR
from app.schemas import Area, Level

HINTS_FILE = BACKEND_DIR / "data" / "fallback_hints.json"


class FallbackHint(BaseModel):
    area: Area
    awakening_level: Level
    text: str = Field(min_length=1)


class HintFile(BaseModel):
    hints: list[FallbackHint]


class FallbackHints:
    def __init__(self, path: Path = HINTS_FILE) -> None:
        # utf-8-sig also accepts files saved by Windows Notepad with a hidden marker.
        self.hints = HintFile.model_validate_json(path.read_text(encoding="utf-8-sig")).hints
        missing = set(get_args(Area)) - {hint.area for hint in self.hints}
        if missing:
            raise ValueError(f"{path.name} has no hint for: {', '.join(sorted(missing))}")

    def get(self, area: str, level: int) -> str:
        """Return the hint for this area at this level, or at the nearest level."""
        same_area = [hint for hint in self.hints if hint.area == area]
        return min(same_area, key=lambda hint: abs(hint.awakening_level - level)).text
