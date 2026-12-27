"""A stand-in for the real AI. It needs no key and no internet.

MOCK_MODE makes it misbehave on purpose, to test what players see when AI fails.
"""

import asyncio
import re

from app.prompts import Prompt

MODES = ("normal", "error", "slow", "empty", "long")
SLOW_SECONDS = 30

REPLIES = {
    "mountain": "Old pages rest near the peak. Read them before you walk down the pass.",
    "jungle": "A small voice is caught among the leaves. Set it free and new paths may grow.",
    "shrine": "Look where the light touches the stone.",
    "cave": "The Guardian remembers what you repeat. Surprise it with something new.",
    "gate": "The crest belongs here, and one power alone is not enough.",
}


class MockProvider:
    def __init__(self, mode: str = "normal") -> None:
        if mode not in MODES:
            raise ValueError(f"MOCK_MODE {mode!r} is not supported. Use one of: {', '.join(MODES)}")
        self.mode = mode

    async def generate(self, prompt: Prompt) -> str:
        if self.mode == "error":
            raise RuntimeError("The mock AI failed on purpose")
        if self.mode == "slow":
            await asyncio.sleep(SLOW_SECONDS)
        if self.mode == "empty":
            return ""
        area = re.search(r"^Area: (\w+)$", prompt.system, re.MULTILINE)
        reply = REPLIES[area.group(1)]
        return " ".join([reply] * 20) if self.mode == "long" else reply

    async def close(self) -> None:
        pass
