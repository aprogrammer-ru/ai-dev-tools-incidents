"""
Отслеживание частоты с поиском первого повтора.

Задача: Advent of Code 2018, День 1 — Chronal Calibration
Источник: https://adventofcode.com/2018/day/1
Разбор:  https://todd.ginsberg.com/post/advent-of-code/2018/day1/

Описание:
---------
Часть 1:
    Начинаем с частоты 0. Применяем изменения (+1, -2, +3...).
    Найти итоговую частоту.

Часть 2:
    Найти первую частоту, которая достигается ДВАЖДЫ.
    Может потребоваться несколько циклов по списку изменений.
"""

import logging
import asyncio
from typing import Set, Optional, Tuple

logger = logging.getLogger(__name__)

_frequency: int = 0
_seen: Set[int] = {0}
_first_repeat: Optional[int] = None


async def apply_change(delta: int) -> Tuple[int, Optional[int]]:
    """
    Применить изменение частоты.

    Args:
        delta: изменение частоты (+/-)

    Returns:
        Tuple[новая_частота, первый_повтор_или_None]
    """
    global _frequency, _seen, _first_repeat

    logger.info(f"apply_change: delta={delta}, current={_frequency}")

    # Читаем текущее значение
    current = _frequency

    await asyncio.sleep(0)  # yield

    # Вычисляем новое значение
    new_freq = current + delta

    await asyncio.sleep(0)  # yield

    # Записываем новое значение
    _frequency = new_freq

    logger.debug(f"apply_change: {current} + {delta} = {new_freq}")

    # Проверяем повтор
    if _first_repeat is None:
        if new_freq in _seen:
            _first_repeat = new_freq
            logger.info(f"apply_change: FIRST REPEAT FOUND: {new_freq}")
        else:
            _seen.add(new_freq)

    return new_freq, _first_repeat


def get_state() -> dict:
    """Получить текущее состояние."""
    return {
        "frequency": _frequency,
        "seen_count": len(_seen),
        "first_repeat": _first_repeat,
    }


def reset_state():
    """Сбросить состояние (для тестов)."""
    global _frequency, _seen, _first_repeat
    _frequency = 0
    _seen = {0}
    _first_repeat = None
    logger.info("frequency state reset")
