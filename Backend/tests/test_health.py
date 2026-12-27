def test_health(make_client):
    reply = make_client().get("/health")
    assert reply.status_code == 200
    assert reply.json() == {"status": "ok"}


def test_cors_allows_only_listed_origins(make_client):
    client = make_client(allowed_origins=("https://game.example",))
    good = client.get("/health", headers={"Origin": "https://game.example"})
    bad = client.get("/health", headers={"Origin": "https://other.example"})
    assert good.headers["access-control-allow-origin"] == "https://game.example"
    assert "access-control-allow-origin" not in bad.headers
