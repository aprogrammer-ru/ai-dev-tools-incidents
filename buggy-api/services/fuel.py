"""
Расчёт топлива для космического корабля.

Задача: Advent of Code 2019, День 1 — The Tyranny of the Rocket Equation
Источник: https://adventofcode.com/2019/day/1
Разбор:  https://todd.ginsberg.com/post/advent-of-code/2019/day1/

Описание:
---------
Часть 1:
    Для запуска модуля нужно топливо. Формула: floor(mass / 3) - 2
    Примеры:
    - Масса 12 → топливо 2
    - Масса 1969 → топливо 654

Часть 2 (рекурсивный режим):
    Топливо тоже имеет массу и требует топлива.
    Повторяем расчёт пока топливо > 0.
    Пример: масса 1969 → 654 + 216 + 70 + 21 + 5 = 966
"""

import logging

logger = logging.getLogger(__name__)


def calculate_fuel(mass: int) -> int:
    """
    Базовый расчёт топлива: floor(mass / 3) - 2
    """
    fuel = mass // 3 - 2
    logger.debug(f"calculate_fuel: mass={mass} -> fuel={fuel}")
    return fuel


def calculate_fuel_recursive(mass: int) -> int:
    """
    Рекурсивный расчёт: топливо для топлива.
    """
    logger.info(f"calculate_fuel_recursive: mass={mass}")

    fuel = calculate_fuel(mass)
    total = fuel + calculate_fuel_recursive(fuel)

    logger.debug(f"calculate_fuel_recursive: mass={mass} -> total={total}")
    return total


def calculate_total_fuel(mass: int, recursive: bool = False) -> int:
    """
    Точка входа для расчёта топлива.

    Args:
        mass: масса модуля
        recursive: если True, учитывать топливо для топлива

    Returns:
        Необходимое количество топлива
    """
    logger.info(f"calculate_total_fuel: mass={mass}, recursive={recursive}")

    if recursive:
        return calculate_fuel_recursive(mass)
    else:
        return calculate_fuel(mass)
