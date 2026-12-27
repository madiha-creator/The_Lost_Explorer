"""Google Gemini, called through the Interactions API.

Docs: https://ai.google.dev/gemini-api/docs/interactions
"""

import httpx

from app.prompts import Prompt
from app.providers.base import ProviderError

URL = "https://generativelanguage.googleapis.com/v1beta/interactions"
API_REVISION = "2026-05-20"
DEFAULT_MODEL = "gemini-3.5-flash-lite"
# A hint needs about 60 tokens. This stops a runaway reply.
MAX_OUTPUT_TOKENS = 512


class GeminiProvider:
    def __init__(self, api_key: str, model: str = "", timeout_seconds: float = 4.0,
                 transport: httpx.AsyncBaseTransport | None = None) -> None:
        self.api_key = api_key
        self.model = model or DEFAULT_MODEL
        # One client for all requests keeps the connection open, which saves time.
        self.client = httpx.AsyncClient(timeout=timeout_seconds, transport=transport)

    async def generate(self, prompt: Prompt) -> str:
        if not self.api_key:
            raise ProviderError("no API key, set AI_API_KEY")
        reply = await self.client.post(
            URL,
            headers={"x-goog-api-key": self.api_key, "Api-Revision": API_REVISION},
            json={
                "model": self.model,
                "system_instruction": prompt.system,
                "input": prompt.user,
                # Google should not store what players type.
                "store": False,
                "generation_config": {
                    "thinking_level": "minimal",
                    "max_output_tokens": MAX_OUTPUT_TOKENS,
                },
            },
        )
        if reply.status_code != 200:
            raise ProviderError(explain(reply))
        return read_text(reply.json())

    async def close(self) -> None:
        await self.client.aclose()


def explain(reply: httpx.Response) -> str:
    """Say what went wrong in our own words. Google's text is never logged."""
    status = reply.status_code
    if status in (401, 403) or "API_KEY_INVALID" in reply.text:
        return f"Gemini refused the API key (status {status}), check AI_API_KEY"
    if status == 404:
        return "Gemini does not know this model (status 404), check AI_MODEL"
    if status == 429:
        return "Gemini request limit reached (status 429)"
    return f"Gemini returned status {status}"


def read_text(body: dict) -> str:
    """Join the text the model wrote. A reply that was cut off is not used."""
    if body["status"] != "completed":
        raise ProviderError("Gemini did not finish its reply")
    return "".join(
        part["text"]
        for step in body["steps"] if step["type"] == "model_output"
        for part in step["content"] if part["type"] == "text"
    )
