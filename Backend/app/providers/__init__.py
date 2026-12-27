from app.config import Settings
from app.providers.base import Provider
from app.providers.mock import MockProvider


def create_provider(settings: Settings) -> Provider:
    if settings.ai_provider == "mock":
        return MockProvider(settings.mock_mode)
    raise ValueError(f"AI_PROVIDER {settings.ai_provider!r} is not supported. Use 'mock'.")
