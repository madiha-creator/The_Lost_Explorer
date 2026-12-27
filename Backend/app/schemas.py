"""Request and reply models. This is the contract shared with Unity."""

from typing import Annotated, Literal

from pydantic import BaseModel, Field

Area = Literal["mountain", "jungle", "shrine", "cave", "gate"]
GuideStyle = Literal["wise", "funny", "mysterious"]
Level = Annotated[int, Field(ge=0, le=3)]
ClueId = Annotated[str, Field(pattern=r"^[a-z0-9_]{1,40}$")]


class HintRequest(BaseModel):
    area: Area
    awakening_level: Level
    discovered_clues: list[ClueId] = Field(max_length=10)
    question: str | None = Field(default=None, max_length=200)
    guide_style: GuideStyle = "wise"

    model_config = {
        "json_schema_extra": {
            "examples": [
                {
                    "area": "shrine",
                    "awakening_level": 1,
                    "discovered_clues": ["journal_clue"],
                    "question": "What should I do?",
                    "guide_style": "wise",
                }
            ]
        }
    }


class HintReply(BaseModel):
    hint: str
    source: Literal["ai", "fallback"]
