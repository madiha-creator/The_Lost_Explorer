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


def test_old_addresses_are_forgotten():
    now = [0.0]
    limiter = RateLimiter(1, clock=lambda: now[0])
    for number in range(CLEANUP_SIZE + 1):
        limiter.seconds_to_wait(str(number))
    now[0] = 61
    limiter.seconds_to_wait("new")
    assert list(limiter.requests) == ["new"]
