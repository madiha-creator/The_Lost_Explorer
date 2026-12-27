"""Checks every AI reply before a player can see it."""

import re
import unicodedata

MAX_CHARACTERS = 200
MAX_SENTENCES = 2

# A sentence ends at a line break, or at . ! ? followed by a space, a quote, a
# capital letter, or the end of the text. "3.5" is not a sentence end, and neither
# is a pause such as "Mmm... look up", which the sleepy guide uses often.
SENTENCE_END = re.compile(
    r"\n+|(?<![.!?。！？])(?!\.{2,}\s+[a-z])[.!?。！？]+(?=\s|$|[\"'”’)\]*]|[A-Z])"
)

LINK = re.compile(
    r"\w+://|www\.|mailto:|\S+@\S+\.\w|\]\(|<\s*a\b"
    r"|\b[a-z0-9-]+\.(?:com|net|org|io|co|gg|ai|app|dev|xyz|info|ly|tv|edu|gov)\b",
    re.IGNORECASE,
)

# Whole words only, so "skill" and "grape" are fine. The team can add more.
UNSAFE_WORDS = (
    r"kill(?:s|ed|er|ing)?", r"murder\w*", r"suicid\w*", r"self[- ]harm\w*", r"tortur\w*",
    r"rap(?:e|es|ed|ist|ing)", r"sex\w*", r"porn\w*", r"naked", r"nud(?:e|es|ity)",
    r"cocaine", r"heroin", r"drugs?", r"terroris\w*", r"nazis?",
    r"\w*fuck\w*", r"\w*shit\w*", r"bitch\w*", r"bastards?", r"assholes?", r"cunts?", r"whores?", r"sluts?",
)
UNSAFE = re.compile(rf"\b(?:{'|'.join(UNSAFE_WORDS)})\b", re.IGNORECASE)


def clean_reply(text: object) -> str | None:
    """Return the text ready to show, or None if any check fails."""
    if not isinstance(text, str):
        return None
    # Turn look-alike characters into normal ones and drop invisible ones, so
    # they cannot hide a link or an unsafe word.
    text = unicodedata.normalize("NFKC", text)
    text = "".join(c for c in text if c.isspace() or unicodedata.category(c)[0] != "C").strip()

    sentences = [part for part in SENTENCE_END.split(text) if any(c.isalnum() for c in part)]
    if not sentences or len(sentences) > MAX_SENTENCES:
        return None
    text = " ".join(text.split())
    if len(text) > MAX_CHARACTERS or LINK.search(text) or UNSAFE.search(text):
        return None
    return text
