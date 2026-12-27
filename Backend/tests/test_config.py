import pytest

from app import config
from app.config import Settings, load_settings

NAMES = ["AI_PROVIDER", "AI_API_KEY", "AI_MODEL", "AI_TIMEOUT_SECONDS", "RATE_LIMIT_PER_MINUTE",
         "ALLOWED_ORIGINS", "MOCK_MODE", "RENDER", "VERCEL"]


@pytest.fixture(autouse=True)
def clean_environment(monkeypatch, tmp_path):
    """Point the settings at an empty folder and undo every change afterwards."""
    monkeypatch.setattr(config, "BACKEND_DIR", tmp_path)
    for name in NAMES:
        monkeypatch.setenv(name, "")
        monkeypatch.delenv(name)


def test_works_without_env_file():
    assert load_settings() == Settings()


def test_reads_env_file_saved_by_notepad(tmp_path):
    (tmp_path / ".env").write_text(
        "RATE_LIMIT_PER_MINUTE=3\nALLOWED_ORIGINS=https://a.example/, https://b.example\n", encoding="utf-8-sig")
    settings = load_settings()
    assert settings.rate_limit_per_minute == 3
    assert settings.allowed_origins == ("https://a.example", "https://b.example")


@pytest.mark.parametrize("value", ["abc", "0", "-1", "nan", "inf"])
def test_bad_number_gives_a_clear_message(monkeypatch, value):
    monkeypatch.setenv("AI_TIMEOUT_SECONDS", value)
    with pytest.raises(ValueError, match="AI_TIMEOUT_SECONDS must be a number above 0"):
        load_settings()


@pytest.mark.parametrize("name, value, host", [("VERCEL", "1", "vercel"), ("RENDER", "true", "render")])
def test_host_is_detected(monkeypatch, name, value, host):
    monkeypatch.setenv(name, value)
    assert load_settings().host == host


def test_key_is_hidden_when_settings_are_printed():
    assert "secret" not in repr(Settings(ai_api_key="secret"))
