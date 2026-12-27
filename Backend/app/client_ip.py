"""Finds the address of the player, also when the server runs behind Render's proxy."""

import ipaddress

from fastapi import Request


def client_ip(request: Request, behind_render: bool) -> str:
    if behind_render:
        # On Render every request comes through Cloudflare, which sets the first
        # header itself. Render documents the second one, but a client can put a
        # false address at the start of it, so it is only the backup.
        forwarded = request.headers.get("x-forwarded-for", "").split(",")[0]
        for value in (request.headers.get("cf-connecting-ip", ""), forwarded):
            if ip := valid_ip(value):
                return ip
    return request.client.host if request.client else "unknown"


def valid_ip(value: str) -> str | None:
    try:
        return str(ipaddress.ip_address(value.strip()))
    except ValueError:
        return None
