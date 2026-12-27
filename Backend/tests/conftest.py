import os

# Set before the app is imported. Real variables win over .env, so the tests use the
# mock AI and never hold the real key, whatever .env says.
os.environ.update({
    "AI_PROVIDER": "mock", "AI_API_KEY": "", "AI_MODEL": "", "AI_TIMEOUT_SECONDS": "",
    "RATE_LIMIT_PER_MINUTE": "", "ALLOWED_ORIGINS": "", "MOCK_MODE": "", "RENDER": "", "VERCEL": "",
})

import httpx
import pytest
from fastapi.testclient import TestClient

from app.config import Settings
from app.main import create_app


@pytest.fixture(autouse=True)
def no_internet(monkeypatch):
    """Any attempt to call a real AI fails the test."""

    async def blocked(*_):
        pytest.fail("A test tried to use the internet")

    monkeypatch.setattr(httpx.AsyncHTTPTransport, "handle_async_request", blocked)


@pytest.fixture
def make_client():
    """Build a client with test settings. Nothing is read from .env."""

    def make(provider=None, **settings):
        settings = {"rate_limit_per_minute": 1000} | settings
        return TestClient(create_app(Settings(**settings), provider))

    return make


@pytest.fixture
def body():
    return {
        "area": "shrine",
        "awakening_level": 1,
        "discovered_clues": ["journal_clue"],
        "question": "What should I do?",
        "guide_style": "wise",
    }
