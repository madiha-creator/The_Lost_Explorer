"""Reads the settings from environment variables and Backend/.env."""

import os
from dataclasses import dataclass, field
from pathlib import Path

from dotenv import load_dotenv

BACKEND_DIR = Path(__file__).resolve().parent.parent


@dataclass(frozen=True)
class Settings:
    ai_provider: str = "mock"
    # repr=False keeps the key out of logs if the settings are ever printed.
    ai_api_key: str = field(default="", repr=False)
    ai_model: str = ""
    ai_timeout_seconds: float = 4.0
    rate_limit_per_minute: int = 10
    allowed_origins: tuple[str, ...] = ()
    mock_mode: str = "normal"
    behind_render: bool = False


def _text(name: str, default: str = "") -> str:
    return os.environ.get(name, "").strip() or default


def _positive(name: str, default: str, convert):
    raw = _text(name, default)
    try:
        value = convert(raw)
    except ValueError:
        value = 0
    if not 0 < value < float("inf"):
        raise ValueError(f"{name} must be a number above 0, but it is {raw!r}")
    return value


def load_settings() -> Settings:
    # Real environment variables win over .env, so a host can set its own values.
    # utf-8-sig also accepts files saved by Windows Notepad with a hidden marker.
    load_dotenv(BACKEND_DIR / ".env", encoding="utf-8-sig")
    origins = _text("ALLOWED_ORIGINS").split(",")
    return Settings(
        ai_provider=_text("AI_PROVIDER", "mock").lower(),
        ai_api_key=_text("AI_API_KEY"),
        ai_model=_text("AI_MODEL"),
        ai_timeout_seconds=_positive("AI_TIMEOUT_SECONDS", "4", float),
        rate_limit_per_minute=_positive("RATE_LIMIT_PER_MINUTE", "10", int),
        allowed_origins=tuple(o.strip().rstrip("/") for o in origins if o.strip()),
        mock_mode=_text("MOCK_MODE", "normal").lower(),
        # Render sets RENDER=true by itself. Elsewhere the proxy headers can be faked.
        behind_render=_text("RENDER").lower() == "true",
    )
