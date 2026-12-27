"""Finds the address of the player, also when the server runs behind a host's proxy."""

import ipaddress

from fastapi import Request


def client_ip(request: Request, host: str) -> str:
    """host is "vercel", "render", or "" when no known proxy is in front of the server.

    Each host has its own safe header. A header from the other host is never read,
    because a client can send it with a false address.
    """
    if host == "vercel":
        # Vercel overwrites this header, so the client cannot choose the value.
        # https://vercel.com/docs/headers/request-headers#x-forwarded-for
        # If there is ever a list, the last address is the one the proxy added.
        candidates = [",".join(request.headers.getlist("x-forwarded-for")).split(",")[-1]]
    elif host == "render":
        # On Render every request comes through Cloudflare, which sets the first
        # header itself. Render documents the second one, but a client can put a
        # false address at the start of it, so it is only the backup.
        candidates = [request.headers.get("cf-connecting-ip", ""),
                      request.headers.get("x-forwarded-for", "").split(",")[0]]
    else:
        candidates = []
    for value in candidates:
        if ip := valid_ip(value):
            return ip
    return request.client.host if request.client else "unknown"


def valid_ip(value: str) -> str | None:
    try:
        return str(ipaddress.ip_address(value.strip()))
    except ValueError:
        return None
