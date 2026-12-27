"""Creates a hint for the player, and uses a fallback if the AI cannot help."""

import asyncio
import logging

from app.config import Settings
from app.fallback import FallbackHints
from app.prompts import build_hint_prompt
from app.providers.base import Provider, ProviderError
from app.safety import clean_reply
from app.schemas import HintReply, HintRequest

log = logging.getLogger("lost_explorer")


class HintService:
    def __init__(self, provider: Provider, settings: Settings) -> None:
        self.provider = provider
        self.settings = settings
        self.fallback = FallbackHints()

    async def create(self, request: HintRequest) -> HintReply:
        text, problem = await self._ask_ai(request)
        if text:
            return HintReply(hint=text, source="ai")
        log.warning("Fallback hint used: area=%s level=%s reason=%s",
                    request.area, request.awakening_level, problem)
        return HintReply(hint=self.fallback.get(request.area, request.awakening_level), source="fallback")

    async def _ask_ai(self, request: HintRequest) -> tuple[str | None, str]:
        """Return (text, "") or (None, reason)."""
        try:
            raw = await asyncio.wait_for(
                self.provider.generate(build_hint_prompt(request)),
                self.settings.ai_timeout_seconds,
            )
        except TimeoutError:
            return None, "timeout"
        except ProviderError as error:
            return None, str(error)
        except Exception as error:
            # Log only the type. The message of an AI error can contain the key.
            return None, f"error {type(error).__name__}"
        text = clean_reply(raw)
        key = self.settings.ai_api_key
        if text is None or (key and key in text):
            return None, "reply did not pass the checks"
        return text, ""
