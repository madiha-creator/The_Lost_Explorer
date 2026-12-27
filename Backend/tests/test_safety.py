import pytest

from app.fallback import FallbackHints
from app.providers.mock import REPLIES
from app.safety import clean_reply


@pytest.mark.parametrize(
    "text",
    [
        "Look up.",
        "Wait... look up.",
        "Mmm... the journal first. Then the pass.",
        'The journal says "look up." Follow it.',
        "Your skill will grow. Walk 3.5 steps",
        "a" * 200,
    ],
)
def test_good_replies_pass(text):
    assert clean_reply(text) == text


def test_extra_spaces_are_removed():
    assert clean_reply("  Look   up.\n") == "Look up."


@pytest.mark.parametrize(
    "text",
    [
        None, 42, "", "   \n ", "...", "\u200b",
        "a" * 201,
        "One. Two. Three.", "One.Two.Three.", "One... Two... Three...", "Oh... one. Two! Three?",
        "One\nTwo\nThree",
        "Go to https://example.com now", "See www.example.org", "Visit example.com", "[here](x)", "Ask me@example.com",
        "Kill it.", "What the FUCK.", "Go k\u200bill it.", "ｋｉｌｌ it.",
    ],
)
def test_bad_replies_are_rejected(text):
    assert clean_reply(text) is None


def test_our_own_hints_pass_the_same_checks():
    for text in [hint.text for hint in FallbackHints().hints] + list(REPLIES.values()):
        assert clean_reply(text) == text
