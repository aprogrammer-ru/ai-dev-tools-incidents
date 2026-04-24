# Buggy Math API (C#)

Учебный сервис для практики анализа инцидентов.

## Запуск

```bash
cd buggy-api-csharp

# Восстановление зависимостей
dotnet restore

# Запуск сервера
dotnet run
```

По умолчанию приложение поднимается на `http://localhost:5107` (и `https://localhost:7246` для https-профиля).

## Эндпоинты

### POST /fuel
Расчёт топлива для космического корабля.

```bash
curl -X POST http://localhost:5107/fuel \
  -H "Content-Type: application/json" \
  -d "{\"mass\": 1969, \"recursive\": false}"
```

### POST /count-paths
Подсчёт количества путей через адаптеры.

```bash
curl -X POST http://localhost:5107/count-paths \
  -H "Content-Type: application/json" \
  -d "{\"adapters\": [1, 2, 3, 4, 7, 8, 9]}"
```

### POST /frequency
Отслеживание частоты с поиском первого повтора.

```bash
# Применить изменение
curl -X POST http://localhost:5107/frequency \
  -H "Content-Type: application/json" \
  -d "{\"delta\": 3}"

# Получить состояние
curl http://localhost:5107/frequency

# Сбросить состояние
curl -X POST http://localhost:5107/frequency/reset
```

## API Docs

После запуска:
- Swagger UI: `http://localhost:5107/swagger`
- OpenAPI JSON: `http://localhost:5107/swagger/v1/swagger.json`
