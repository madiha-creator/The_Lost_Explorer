"""Starts the real server, sends real HTTP requests, and prints PASS or FAIL.

Run from Backend/ inside the virtual environment:  python verify.py
"""

import os
import signal
import socket
import subprocess
import sys
import tempfile
import threading
import time
from concurrent.futures import ThreadPoolExecutor
from contextlib import contextmanager
from pathlib import Path

import httpx

BACKEND_DIR = Path(__file__).resolve().parent
FAKE_KEY = "verify-fake-key-7f3a91"  # not a real key, used to look for leaks
WINDOWS = sys.platform == "win32"

AREAS = ("mountain", "jungle", "shrine", "cave", "gate")
HINT = {
    "area": "shrine",
    "awakening_level": 1,
    "discovered_clues": ["journal_clue"],
    "question": "What should I do?",
    "guide_style": "wise",
}

SERVERS_AT_ONCE = 4

results: list[bool] = []
seen: list[str] = []  # every reply and every log, searched for the key at the end
used_ports: set[int] = set()
lock = threading.Lock()
group = threading.local()  # the lines of the group running in this thread


def check(name: str, expected: str, real: str, passed: bool) -> None:
    results.append(passed)
    group.lines.append(f"{'PASS' if passed else 'FAIL'} | {name} | expected: {expected} | real: {real}")


def run_group(job) -> list[str]:
    """Run one group of checks. A crash counts as a failed check, never as a pass."""
    group.lines = []
    try:
        job()
    except Exception as error:
        check(job.__name__, "no crash", f"{type(error).__name__}: {error}", False)
    return group.lines


def free_port() -> int:
    with lock:
        while True:
            with socket.socket() as s:
                s.bind(("127.0.0.1", 0))
                port = s.getsockname()[1]
            if port not in used_ports:
                used_ports.add(port)
                return port


def stop(process: subprocess.Popen) -> None:
    """Stop the server like Ctrl+C would, and force it only if it does not listen."""
    if process.poll() is None:
        if WINDOWS:
            process.send_signal(signal.CTRL_BREAK_EVENT)
        else:
            os.killpg(process.pid, signal.SIGINT)
        try:
            process.wait(15)
        except subprocess.TimeoutExpired:
            if WINDOWS:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
            else:
                os.killpg(process.pid, signal.SIGKILL)
            process.wait(15)


@contextmanager
def server(*extra_args: str, **settings: str):
    """Run uvicorn on a free port. Every setting is given, so a local .env changes nothing.

    The mock AI is used unless the caller asks for another one. Only verify_live.py does.
    """
    env = os.environ | {
        "AI_PROVIDER": "mock",
        "AI_API_KEY": FAKE_KEY,
        "AI_MODEL": "",
        "AI_TIMEOUT_SECONDS": "4",
        "RATE_LIMIT_PER_MINUTE": "10",
        "ALLOWED_ORIGINS": "",
        "MOCK_MODE": "normal",
        "RENDER": "",
        "VERCEL": "",
    } | settings
    port = free_port()
    command = [sys.executable, "-m", "uvicorn", "app.main:app", "--port", str(port), *extra_args]
    options = {"creationflags": subprocess.CREATE_NEW_PROCESS_GROUP} if WINDOWS else {"start_new_session": True}
    with tempfile.TemporaryFile() as log:
        process = subprocess.Popen(command, cwd=BACKEND_DIR, env=env, stdout=log, stderr=log, **options)
        try:
            with httpx.Client(base_url=f"http://127.0.0.1:{port}", timeout=15, trust_env=False,
                              event_hooks={"response": [remember]}) as client:
                wait_until_ready(client, process)
                yield client
        finally:
            stop(process)
            log.seek(0)
            text = log.read().decode("utf-8", "replace")
            seen.append(text)
            if "Uvicorn running" not in text:
                group.lines.append(text)


def remember(response: httpx.Response) -> None:
    response.read()
    seen.append(f"{response.headers} {response.text}")


def wait_until_ready(client: httpx.Client, process: subprocess.Popen) -> None:
    deadline = time.monotonic() + 40
    while time.monotonic() < deadline and process.poll() is None:
        try:
            client.get("/health")
            return
        except httpx.TransportError:
            time.sleep(0.1)
    raise RuntimeError("the server did not start")


def check_basics() -> None:
    with server("--reload") as client:
        check_setup(client)
        check_hint(client)


def check_combinations() -> None:
    with server(RATE_LIMIT_PER_MINUTE="1000") as client:
        check_all_combinations(client, "ai")


def check_setup(client: httpx.Client) -> None:
    check("server starts with --reload", "running", "running", True)
    reply = client.get("/health")
    check("/health", '200 {"status":"ok"}', f"{reply.status_code} {reply.text}",
          reply.status_code == 200 and reply.json() == {"status": "ok"})
    reply = client.get("/docs")
    page = "swagger-ui" in reply.text
    check("/docs opens", "200 docs page", f"{reply.status_code} {'docs page' if page else 'other page'}",
          reply.status_code == 200 and page)


def is_hint(reply: httpx.Response, source: str) -> bool:
    """Status 200, exactly the two contract fields, and a short text."""
    if reply.status_code != 200:
        return False
    body = reply.json()
    return set(body) == {"hint", "source"} and body["source"] == source and 0 < len(body["hint"]) <= 200


def check_hint(client: httpx.Client) -> None:
    reply = client.post("/v1/hint", json=HINT)
    check("normal hint", '200 short hint, source "ai"', f"{reply.status_code} {reply.text}", is_hint(reply, "ai"))
    for name, change in (
        ('area "beach"', {"area": "beach"}),
        ("awakening_level 4", {"awakening_level": 4}),
        ("300 character question", {"question": "a" * 300}),
    ):
        reply = client.post("/v1/hint", json=HINT | change)
        check(name, "422", str(reply.status_code), reply.status_code == 422)


def check_all_combinations(client: httpx.Client, source: str) -> None:
    good = 0
    for area in AREAS:
        for level in range(4):
            reply = client.post("/v1/hint", json=HINT | {"area": area, "awakening_level": level})
            good += is_hint(reply, source)
    check(f"all 20 area and level combinations, source {source}", "20 hints", f"{good} hints", good == 20)


def check_error() -> None:
    check_fallback("error")


def check_empty() -> None:
    check_fallback("empty")


def check_long() -> None:
    check_fallback("long")


def check_slow() -> None:
    check_fallback("slow")


def check_fallback(mode: str) -> None:
    with server(MOCK_MODE=mode, RATE_LIMIT_PER_MINUTE="1000") as client:
        start = time.monotonic()
        reply = client.post("/v1/hint", json=HINT)
        seconds = time.monotonic() - start
        check(f"MOCK_MODE={mode}", '200, source "fallback", under 5 seconds',
              f"{reply.status_code} {reply.text} in {seconds:.2f}s", is_hint(reply, "fallback") and seconds < 5)
        if mode == "error":
            check_all_combinations(client, "fallback")


def check_rate_limit() -> None:
    with server() as client:
        codes = [client.post("/v1/hint", json=HINT).status_code for _ in range(11)]
        check("requests 1 to 10 in one minute", "200 ten times", str(codes[:10]), codes[:10] == [200] * 10)
        check("request 11 in one minute", "429", str(codes[10]), codes[10] == 429)
        reply = client.get("/health")
        check("/health has no limit", "200 after the 429", str(reply.status_code), reply.status_code == 200)


def check_behind_render() -> None:
    # The same two variables that Render sets by itself.
    with server(RENDER="true", FORWARDED_ALLOW_IPS="*", RATE_LIMIT_PER_MINUTE="1") as client:
        def code(ip: str, forwarded: str) -> int:
            headers = {"CF-Connecting-IP": ip, "X-Forwarded-For": forwarded}
            return client.post("/v1/hint", json=HINT, headers=headers).status_code

        codes = [code("203.0.113.1", "203.0.113.1"), code("203.0.113.2", "203.0.113.2")]
        check("behind Render, two players with limit 1", "[200, 200]", str(codes), codes == [200, 200])
        fake = code("203.0.113.1", "198.51.100.9, 203.0.113.1")
        check("behind Render, player 1 again with a false address", "429", str(fake), fake == 429)


def check_behind_vercel() -> None:
    # On Vercel, X-Forwarded-For always holds the real address. A client can still
    # send the headers of other hosts, so those must change nothing.
    with server(VERCEL="1", RATE_LIMIT_PER_MINUTE="1") as client:
        def code(ip: str, fake: str) -> int:
            headers = {"X-Forwarded-For": ip, "CF-Connecting-IP": fake, "X-Real-IP": fake}
            return client.post("/v1/hint", json=HINT, headers=headers).status_code

        codes = [code("203.0.113.1", "198.51.100.1"), code("203.0.113.2", "198.51.100.2")]
        check("behind Vercel, two players with limit 1", "[200, 200]", str(codes), codes == [200, 200])
        fake = code("203.0.113.1", "198.51.100.9")
        check("behind Vercel, player 1 again with a false address", "429", str(fake), fake == 429)


def check_no_key() -> None:
    leaks = sum(FAKE_KEY in text for text in seen)
    check("API key in replies or logs", f"0 leaks in {len(seen)} texts", f"{leaks} leaks", leaks == 0)


def main() -> int:
    # Each group has its own server, so the groups can run at the same time.
    jobs = [check_basics, check_combinations, check_error, check_empty, check_long, check_slow, check_rate_limit,
            check_behind_render, check_behind_vercel]
    with ThreadPoolExecutor(SERVERS_AT_ONCE) as pool:
        for lines in pool.map(run_group, jobs):
            print(*lines, sep="\n", flush=True)
    print(*run_group(check_no_key), sep="\n")
    return finish()


def finish(success: str = "ALL CHECKS PASSED") -> int:
    failed = results.count(False)
    print(f"CHECKS FAILED: {failed}" if failed else success)
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
