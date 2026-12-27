import pytest
from fastapi.testclient import TestClient

from app.config import Settings
from app.main import create_app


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
