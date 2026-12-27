"""The web app: routes and CORS."""

from contextlib import asynccontextmanager

from fastapi import Depends, FastAPI, Request
from fastapi.exceptions import RequestValidationError
from fastapi.middleware.cors import CORSMiddleware
from fastapi.responses import JSONResponse

from app.config import Settings, load_settings
from app.providers import create_provider
from app.providers.base import Provider
from app.rate_limit import RateLimiter
from app.schemas import HintReply, HintRequest
from app.services.hint import HintService


def create_app(settings: Settings | None = None, provider: Provider | None = None) -> FastAPI:
    settings = settings or load_settings()
    provider = provider or create_provider(settings)
    hints = HintService(provider, settings)
    limit = RateLimiter(settings.rate_limit_per_minute, settings.behind_render)

    @asynccontextmanager
    async def lifespan(_: FastAPI):
        yield
        await provider.close()

    app = FastAPI(title="The Lost Explorer API", version="1.0.0", lifespan=lifespan)

    if settings.allowed_origins:
        app.add_middleware(
            CORSMiddleware,
            allow_origins=list(settings.allowed_origins),
            allow_methods=["GET", "POST"],
            allow_headers=["Content-Type"],
        )

    @app.exception_handler(RequestValidationError)
    async def invalid_request(_: Request, error: RequestValidationError) -> JSONResponse:
        # The default reply repeats the bad input. That crashes on broken text, such
        # as half an emoji, so only say where the problem is and what is wrong.
        detail = [{"loc": e["loc"], "msg": e["msg"], "type": e["type"]} for e in error.errors()]
        return JSONResponse({"detail": detail}, status_code=422)

    @app.get("/health")
    async def health() -> dict[str, str]:
        return {"status": "ok"}

    @app.post("/v1/hint", dependencies=[Depends(limit)])
    async def hint(request: HintRequest) -> HintReply:
        return await hints.create(request)

    return app


app = create_app()
