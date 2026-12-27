import pytest

from app.rate_limit import CLEANUP_SIZE, RateLimiter


def test_request_11_returns_429(make_client, body):
    client = make_client(rate_limit_per_minute=10)
    codes = [client.post("/v1/hint", json=body).status_code for _ in range(11)]
    assert codes == [200] * 10 + [429]
    assert client.get("/health").status_code == 200


def test_429_says_how_long_to_wait(make_client, body):
    client = make_client(rate_limit_per_minute=1)
    client.post("/v1/hint", json=body)
    assert 1 <= int(client.post("/v1/hint", json=body).headers["Retry-After"]) <= 60


def test_limit_is_per_ip_and_ends_after_a_minute():
    now = [0.0]
    limiter = RateLimiter(2, clock=lambda: now[0])
    assert [limiter.seconds_to_wait("a") for _ in range(3)] == [0, 0, 60]
    assert limiter.seconds_to_wait("b") == 0
    now[0] = 59.5
    assert limiter.seconds_to_wait("a") == 1
    now[0] = 60
    assert limiter.seconds_to_wait("a") == 0


def codes_for(client, body, *headers):
    return [client.post("/v1/hint", json=body, headers=h).status_code for h in headers]


@pytest.mark.parametrize("header", ["CF-Connecting-IP", "X-Forwarded-For"])
def test_players_behind_render_have_their_own_limit(make_client, body, header):
    client = make_client(rate_limit_per_minute=1, host="render")
    one, two = {header: "203.0.113.1"}, {header: "203.0.113.2"}
    assert codes_for(client, body, one, two, one) == [200, 200, 429]


def test_false_address_does_not_avoid_the_limit_on_render(make_client, body):
    client = make_client(rate_limit_per_minute=1, host="render")
    headers = [{"CF-Connecting-IP": "203.0.113.1", "X-Forwarded-For": f"198.51.100.{n}"} for n in (1, 2)]
    assert codes_for(client, body, *headers) == [200, 429]


def test_proxy_headers_are_ignored_without_a_known_host(make_client, body):
    client = make_client(rate_limit_per_minute=1)
    headers = [{"CF-Connecting-IP": f"203.0.113.{n}", "X-Forwarded-For": f"203.0.113.{n}"} for n in (1, 2)]
    assert codes_for(client, body, *headers) == [200, 429]


def test_players_on_vercel_have_their_own_limit(make_client, body):
    client = make_client(rate_limit_per_minute=1, host="vercel")
    one, two = {"X-Forwarded-For": "203.0.113.1"}, {"X-Forwarded-For": "203.0.113.2"}
    assert codes_for(client, body, one, two, one) == [200, 200, 429]


@pytest.mark.parametrize(
    "fake",
    [
        # Headers that a client can send, because Vercel does not use them for the address.
        lambda n: {"CF-Connecting-IP": f"198.51.100.{n}", "X-Forwarded-For": "203.0.113.1"},
        lambda n: {"X-Real-IP": f"198.51.100.{n}", "Forwarded": f"for=198.51.100.{n}", "X-Forwarded-For": "203.0.113.1"},
        # Vercel replaces the false address today. This is a second line of defence.
        lambda n: {"X-Forwarded-For": f"198.51.100.{n}, 203.0.113.1"},
    ],
    ids=["cloudflare header", "other headers", "address added in front"],
)
def test_false_address_does_not_avoid_the_limit_on_vercel(make_client, body, fake):
    client = make_client(rate_limit_per_minute=1, host="vercel")
    assert codes_for(client, body, fake(1), fake(2)) == [200, 429]


@pytest.mark.parametrize("host", ["render", "vercel"])
def test_broken_proxy_header_uses_the_connection_address(make_client, body, host):
    client = make_client(rate_limit_per_minute=1, host=host)
    assert codes_for(client, body, {"CF-Connecting-IP": "abc"}, {"X-Forwarded-For": "xyz"}) == [200, 429]


def test_old_addresses_are_forgotten():
    now = [0.0]
    limiter = RateLimiter(1, clock=lambda: now[0])
    for number in range(CLEANUP_SIZE + 1):
        limiter.seconds_to_wait(str(number))
    now[0] = 61
    limiter.seconds_to_wait("new")
    assert list(limiter.requests) == ["new"]
