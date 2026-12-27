"""Tests the Gemini provider against a stand-in for Google. Nothing leaves this computer."""

import json
import logging

import httpx
import pytest

from app import main
from app.config import Settings
from app.providers import create_provider
from app.providers.gemini import DEFAULT_MODEL, GeminiProvider
from app.providers.mock import MockProvider

KEY = "test-secret-key-123"
HINT = "Look where the light touches the stone."


def answer(text=HINT, status="completed"):
    return {"status": status, "steps": [
        {"type": "thought", "signature": "abc"},
        {"type": "model_output", "content": [{"type": "text", "text": text}]},
    ]}


def fake_google(reply, seen=None):
    def handle(request):
        if seen is not None:
            seen.append(request)
        if isinstance(reply, Exception):
            raise reply
        return reply

    return httpx.MockTransport(handle)


def ask(make_client, body, reply, key=KEY, model="", seen=None):
    provider = GeminiProvider(key, model, transport=fake_google(reply, seen))
    return make_client(provider, ai_api_key=key).post("/v1/hint", json=body)


def test_good_reply_reaches_the_player(make_client, body):
    reply = ask(make_client, body, httpx.Response(200, json=answer()))
    assert reply.json() == {"hint": HINT, "source": "ai"}


def test_request_sent_to_google(make_client, body):
    seen = []
    ask(make_client, body, httpx.Response(200, json=answer()), seen=seen)
    sent = json.loads(seen[0].content)
    assert seen[0].headers["x-goog-api-key"] == KEY
    assert KEY not in str(seen[0].url)
    assert sent["model"] == DEFAULT_MODEL
    assert sent["store"] is False
    assert "Area: shrine" in sent["system_instruction"]
    assert body["question"] in sent["input"] and body["question"] not in sent["system_instruction"]


def test_model_can_be_changed(make_client, body):
    seen = []
    ask(make_client, body, httpx.Response(200, json=answer()), model="other-model", seen=seen)
    assert json.loads(seen[0].content)["model"] == "other-model"


@pytest.mark.parametrize(
    "reply, reason",
    [
        (httpx.Response(400, json={"error": {"details": [{"reason": "API_KEY_INVALID"}]}}), "check AI_API_KEY"),
        (httpx.Response(403), "check AI_API_KEY"),
        (httpx.Response(404), "check AI_MODEL"),
        (httpx.Response(429), "limit reached"),
        (httpx.Response(500), "status 500"),
        (httpx.Response(200, json=answer("Look where the", "incomplete")), "did not finish"),
        (httpx.Response(200, json={}), "KeyError"),
        (httpx.Response(200, text="not json"), "JSONDecodeError"),
        (httpx.ConnectError(f"no internet {KEY}"), "ConnectError"),
    ],
)
def test_problem_becomes_fallback_with_a_clear_log(make_client, body, caplog, reply, reason):
    caplog.set_level(logging.DEBUG)
    result = ask(make_client, body, reply)
    assert result.status_code == 200
    assert result.json()["source"] == "fallback"
    assert reason in caplog.text
    assert KEY not in result.text + caplog.text


def test_missing_key_becomes_fallback_without_a_call(make_client, body, caplog):
    seen = []
    reply = ask(make_client, body, httpx.Response(200, json=answer()), key="", seen=seen)
    assert reply.json()["source"] == "fallback"
    assert seen == []
    assert "set AI_API_KEY" in caplog.text


def test_provider_is_chosen_by_the_setting():
    assert isinstance(create_provider(Settings()), MockProvider)
    assert isinstance(create_provider(Settings(ai_provider="gemini")), GeminiProvider)
    with pytest.raises(ValueError, match="'mock' or 'gemini'"):
        create_provider(Settings(ai_provider="other"))


def test_connection_is_closed_when_the_server_stops(make_client):
    provider = GeminiProvider(KEY)
    with make_client(provider):
        assert not provider.client.is_closed
    assert provider.client.is_closed


def test_tests_never_use_the_settings_from_env_file():
    settings = main.load_settings()
    assert settings.ai_provider == "mock"
    assert settings.ai_api_key == ""
