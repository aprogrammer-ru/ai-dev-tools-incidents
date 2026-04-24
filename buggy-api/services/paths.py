"""
Подсчёт количества путей через цепочку адаптеров.

Задача: Advent of Code 2020, День 10 — Adapter Array
Источник: https://adventofcode.com/2020/day/10
Разбор:  https://eduherminio.github.io/blog/solving-aoc-2020-day-10/

Описание:
---------
Часть 1:
    Адаптеры имеют рейтинг joltage. Каждый адаптер принимает вход
    на 1-3 jolt ниже своего рейтинга. Нужно использовать все адаптеры
    и посчитать разницы между ними.

Часть 2:
    Подсчитать ВСЕ возможные комбинации адаптеров.
    Ответ может быть триллионами!
"""

import logging
from typing import List

logger = logging.getLogger(__name__)


def count_paths_naive(adapters: List[int]) -> int:
    """
    Наивный рекурсивный подсчёт путей.
    """
    if not adapters:
        return 1

    sorted_adapters = sorted(adapters)
    target = max(sorted_adapters) + 3

    logger.info(f"count_paths_naive: {len(sorted_adapters)} adapters, target={target}")

    def count_from(current: int, remaining: List[int]) -> int:
        """Рекурсивно считаем пути от current до target."""

        if not remaining:
            return 1 if target - current <= 3 else 0

        total = 0
        for i, adapter in enumerate(remaining):
            diff = adapter - current
            if diff > 3:
                break
            if 1 <= diff <= 3:
                total += count_from(adapter, remaining[i + 1:])

        return total

    result = count_from(0, sorted_adapters)
    logger.info(f"count_paths_naive: result={result}")
    return result


def count_paths(adapters: List[int]) -> int:
    """
    Точка входа для подсчёта путей.

    Args:
        adapters: список рейтингов адаптеров

    Returns:
        Количество возможных комбинаций
    """
    return count_paths_naive(adapters)
