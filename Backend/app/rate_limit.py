"""Limits how many requests one IP address can send.

Stored in memory only. If the host runs several copies of the server, each copy
counts alone, so a player can send more than the limit in total.
"""

import math
import time
from collections import deque
from collections.abc import Callable

from fastapi import HTTPException, Request

from app.client_ip import client_ip

WINDOW_SECONDS = 60
CLEANUP_SIZE = 1000


class RateLimiter:
    """Used as a FastAPI dependency on the routes that need a limit."""

    def __init__(self, limit: int, host: str = "",
                 clock: Callable[[], float] = time.monotonic) -> None:
        self.limit = limit
        self.host = host
        self.clock = clock
        self.requests: dict[str, deque[float]] = {}

    async def __call__(self, request: Request) -> None:
        wait = self.seconds_to_wait(client_ip(request, self.host))
        if wait:
            raise HTTPException(429, "Too many requests. Please wait a moment.", {"Retry-After": str(wait)})

    def seconds_to_wait(self, ip: str) -> int:
        """Count this request and return 0, or return how long to wait if over the limit."""
        now = self.clock()
        if len(self.requests) > CLEANUP_SIZE:
            self.requests = {k: v for k, v in self.requests.items() if now - v[-1] < WINDOW_SECONDS}
        times = self.requests.setdefault(ip, deque())
        while times and now - times[0] >= WINDOW_SECONDS:
            times.popleft()
        if len(times) >= self.limit:
            return math.ceil(times[0] + WINDOW_SECONDS - now)
        times.append(now)
        return 0
