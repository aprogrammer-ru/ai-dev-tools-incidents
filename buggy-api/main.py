"""
Buggy Math API — учебный сервис для практики анализа инцидентов.

Эндпоинты:
    POST /fuel            — расчёт топлива (AoC 2019 Day 1)
    POST /count-paths     — подсчёт путей (AoC 2020 Day 10)
    POST /frequency       — отслеживание частоты (AoC 2018 Day 1)
"""

import asyncio
import logging
import sys
from typing import List, Optional

from pydantic import BaseModel, Field
from starlette.middleware.base import BaseHTTPMiddleware
from starlette.requests import Request
from starlette.responses import JSONResponse

from fastapi import FastAPI, HTTPException

REQUEST_TIMEOUT = 15  # секунд


class TimeoutMiddleware(BaseHTTPMiddleware):
    async def dispatch(self, request: Request, call_next):
        try:
            return await asyncio.wait_for(call_next(request), timeout=REQUEST_TIMEOUT)
        except asyncio.TimeoutError:
            return JSONResponse(
                {"detail": f"Request timeout after {REQUEST_TIMEOUT}s"},
                status_code=504
            )

from services.fuel import calculate_total_fuel
from services.paths import count_paths
from services.frequency import apply_change, get_state, reset_state

# Настройка логирования
logging.basicConfig(
    level=logging.DEBUG,
    format="%(asctime)s [%(levelname)s] %(name)s: %(message)s",
    handlers=[
        logging.StreamHandler(sys.stdout),
        logging.FileHandler("logs/app.log"),
    ]
)
logger = logging.getLogger(__name__)

app = FastAPI(
    title="Buggy Math API",
    description="Учебный сервис для практики анализа инцидентов",
    version="0.1.0",
)
app.add_middleware(TimeoutMiddleware)


# === Модели запросов/ответов ===

class FuelRequest(BaseModel):
    """Запрос расчёта топлива."""
    mass: int = Field(..., gt=0, description="Масса модуля")
    recursive: bool = Field(False, description="Учитывать топливо для топлива")


class FuelResponse(BaseModel):
    """Ответ расчёта топлива."""
    mass: int
    fuel: int
    recursive: bool


class PathsRequest(BaseModel):
    """Запрос подсчёта путей."""
    adapters: List[int] = Field(..., description="Список рейтингов адаптеров")


class PathsResponse(BaseModel):
    """Ответ подсчёта путей."""
    adapters_count: int
    paths_count: int


class FrequencyRequest(BaseModel):
    """Запрос изменения частоты."""
    delta: int = Field(..., description="Изменение частоты (+/-)")


class FrequencyResponse(BaseModel):
    """Ответ изменения частоты."""
    frequency: int
    first_repeat: Optional[int]


class FrequencyStateResponse(BaseModel):
    """Состояние отслеживания частоты."""
    frequency: int
    seen_count: int
    first_repeat: Optional[int]


# === Эндпоинты ===

@app.post("/fuel", response_model=FuelResponse)
async def fuel_endpoint(request: FuelRequest):
    """
    Расчёт топлива для космического корабля.

    Формула: floor(mass / 3) - 2

    Если recursive=True, топливо тоже требует топлива.
    """
    logger.info(f"POST /fuel: mass={request.mass}, recursive={request.recursive}")

    try:
        fuel = calculate_total_fuel(request.mass, request.recursive)
        return FuelResponse(
            mass=request.mass,
            fuel=fuel,
            recursive=request.recursive,
        )
    except Exception as e:
        logger.exception(f"Error in /fuel: mass={request.mass}, recursive={request.recursive}")
        raise HTTPException(status_code=500, detail=str(e))


@app.post("/count-paths", response_model=PathsResponse)
async def count_paths_endpoint(request: PathsRequest):
    """
    Подсчёт количества путей через адаптеры.

    Каждый адаптер принимает вход на 1-3 ниже своего рейтинга.
    Считаем все возможные комбинации.
    """
    logger.info(f"POST /count-paths: {len(request.adapters)} adapters")

    try:
        paths = count_paths(request.adapters)
        return PathsResponse(
            adapters_count=len(request.adapters),
            paths_count=paths,
        )
    except Exception as e:
        logger.exception(f"Unexpected error in /count-paths: {e}")
        raise HTTPException(status_code=500, detail=str(e))


@app.post("/frequency", response_model=FrequencyResponse)
async def frequency_endpoint(request: FrequencyRequest):
    """
    Применить изменение частоты.

    Отслеживает все посещённые частоты и находит первый повтор.
    """
    logger.info(f"POST /frequency: delta={request.delta}")

    try:
        frequency, first_repeat = await apply_change(request.delta)
        return FrequencyResponse(
            frequency=frequency,
            first_repeat=first_repeat,
        )
    except Exception as e:
        logger.exception(f"Unexpected error in /frequency: {e}")
        raise HTTPException(status_code=500, detail=str(e))


@app.get("/frequency", response_model=FrequencyStateResponse)
async def frequency_state_endpoint():
    """Получить текущее состояние частоты."""
    state = get_state()
    return FrequencyStateResponse(**state)


@app.post("/frequency/reset")
async def frequency_reset_endpoint():
    """Сбросить состояние частоты (для тестов)."""
    reset_state()
    return {"status": "frequency reset"}


@app.get("/health")
async def health():
    """Health check."""
    return {"status": "ok"}


if __name__ == "__main__":
    import uvicorn
    uvicorn.run(app, host="0.0.0.0", port=8000)
