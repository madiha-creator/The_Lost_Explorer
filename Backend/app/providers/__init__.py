from app.config import Settings
from app.providers.base import Provider
from app.providers.gemini import GeminiProvider
from app.providers.mock import MockProvider


def create_provider(settings: Settings) -> Provider:
    if settings.ai_provider == "mock":
        return MockProvider(settings.mock_mode)
    if settings.ai_provider == "gemini":
        return GeminiProvider(settings.ai_api_key, settings.ai_model, settings.ai_timeout_seconds)
    raise ValueError(f"AI_PROVIDER {settings.ai_provider!r} is not supported. Use 'mock' or 'gemini'.")
