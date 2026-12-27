"""The one interface every AI provider must follow."""

from typing import Protocol

from app.prompts import Prompt


class ProviderError(Exception):
    """A failure with a message that is safe to log. Never put a key in it."""


class Provider(Protocol):
    async def generate(self, prompt: Prompt) -> str:
        """Return the raw reply text, or raise any exception if it fails.

        Use async calls only. A blocking call would freeze the whole server and
        the time limit could not stop it.
        """
        ...

    async def close(self) -> None:
        """Called once when the server stops."""
        ...
