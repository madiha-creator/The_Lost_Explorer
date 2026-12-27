import asyncio
import logging
import time

import pytest

from app.fallback import FallbackHints

KEY = "test-secret-key-123"


class FakeAI:
    """Returns the given reply, or raises it if it is an exception."""

    def __init__(self, reply="", delay=0.0):
        self.reply, self.delay = reply, delay

    async def generate(self, prompt):
        await asyncio.sleep(self.delay)
        if isinstance(self.reply, Exception):
            raise self.reply
        return self.reply


def assert_fallback(reply):
    assert reply.status_code == 200
    assert reply.json() == {"hint": FallbackHints().get("shrine", 1), "source": "fallback"}


@pytest.mark.parametrize(
    "reply",
    [RuntimeError("down"), TimeoutError(), "", "a" * 500, "One. Two. Three.", "Go to www.example.com", None],
)
def test_bad_ai_reply_becomes_fallback(make_client, body, reply):
    assert_fallback(make_client(FakeAI(reply)).post("/v1/hint", json=body))


def test_slow_ai_becomes_fallback(make_client, body):
    client = make_client(FakeAI("Too late.", delay=5), ai_timeout_seconds=0.1)
    start = time.monotonic()
    assert_fallback(client.post("/v1/hint", json=body))
    assert time.monotonic() - start < 2


def test_default_time_limit_is_4_seconds(make_client):
    from app.config import Settings

    assert Settings().ai_timeout_seconds == 4


@pytest.mark.parametrize("mode", ["error", "empty", "long"])
def test_mock_modes_become_fallback(make_client, body, mode):
    assert_fallback(make_client(mock_mode=mode).post("/v1/hint", json=body))


@pytest.mark.parametrize("reply", [RuntimeError(f"401 for key {KEY}"), f"The key is {KEY}"])
def test_key_never_appears_in_replies_or_logs(make_client, body, caplog, reply):
    caplog.set_level(logging.DEBUG)
    answer = make_client(FakeAI(reply), ai_api_key=KEY).post("/v1/hint", json=body)
    assert_fallback(answer)
    assert "Fallback hint used" in caplog.text
    assert KEY not in answer.text + str(answer.headers) + caplog.text
