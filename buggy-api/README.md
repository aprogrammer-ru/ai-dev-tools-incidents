# Buggy Math API

Учебный сервис для практики анализа инцидентов.

## Запуск

```bash
cd buggy-api

# Создание и активация виртуального окружения
python3 -m venv .venv
source .venv/bin/activate  # Linux/macOS
# .venv\Scripts\activate   # Windows

# Установка зависимостей
pip install -r requirements.txt

# Запуск сервера
python -m uvicorn main:app --reload --port 8000
```

## Эндпоинты

### POST /fuel
Расчёт топлива для космического корабля.

```bash
curl -X POST http://localhost:8000/fuel \
  -H "Content-Type: application/json" \
  -d '{"mass": 1969, "recursive": false}'
```

### POST /count-paths
Подсчёт количества путей через адаптеры.

```bash
curl -X POST http://localhost:8000/count-paths \
  -H "Content-Type: application/json" \
  -d '{"adapters": [1, 2, 3, 4, 7, 8, 9]}'
```

### POST /frequency
Отслеживание частоты с поиском первого повтора.

```bash
# Применить изменение
curl -X POST http://localhost:8000/frequency \
  -H "Content-Type: application/json" \
  -d '{"delta": 3}'

# Получить состояние
curl http://localhost:8000/frequency

# Сбросить состояние
curl -X POST http://localhost:8000/frequency/reset
```

## API Docs

После запуска: http://localhost:8000/docs
