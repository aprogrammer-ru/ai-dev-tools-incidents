# Баг-репорт: `/frequency` считает неправильно

## 📋 Описание проблемы

Конечная точка `/frequency` возвращает нестабильные результаты:
- **Ожидаемо**: `frequency=10` (при `delta=1` и 10 параллельных запросах)
- **Получается**: `frequency=5-7` (случайные значения)

## 🎯 Воспроизведение

```bash
dotnet run &
# Открываем 10 вкладок в браузере или используем curl
for i in {1..10}; do
  curl -X POST http://localhost:5000/frequency -d '{"delta":1}' &
done
wait

curl http://localhost:5000/frequency
# Результаты: {"frequency":5}, {"frequency":7}, {"frequency":10} ← Нестабильно!
```

## 🔍 Анализ причин

### Мемо-банк (root cause):

1. **Singleton pattern с мутабельным состоянием**
   - Один `FrequencyService` обслуживает все запросы
   - Поля `_frequency`, `_seen`, `_firstRepeat` изменяются параллельно

2. **Race condition**
   - Чтение `_frequency` + вычисление + запись **не атомарно**
   - Между `await Task.Yield()` возможна перекомпоновка потоков

3. **Memory ordering не гарантируется**
   - Без memory barrier изменения могут "теряться" или "проскакивать"
   - Потоки видят несогласованное состояние

4. **HashSet не потокобезопасен**
   - `_seen.Add()` и `_seen.Contains()` могут throw `InvalidOperationException`

### Диаграмма проблемы (Mermaid):

```mermaid
sequenceDiagram
    participant C as Клиент 1
    participant S as FrequencyService (Singleton)
    participant C2 as Клиент 2

    C->>S: POST /frequency delta=1
    S->>S: Read _frequency (value=0)
    S->>S: newFrequency = 0 + 1 = 1
    C2->>S: POST /frequency delta=1
    S->>S: Read _frequency (value=0)  « Видит старое!
    S->>S: newFrequency = 0 + 1 = 1  « Потеря изменений C!
    C->>S: POST /frequency delta=1
    S->>S: Read _frequency (value=0)  « Ещё одна потеря!
    S->>S: Write _frequency = 1
    C2->>S: POST /frequency delta=1
    S->>S: Read _frequency (value=1)
    S->>S: newFrequency = 1 + 1 = 2
    S->>S: Write _frequency = 2
    Note right of S: Итог: frequency=2 (ожидалось 3)!

    S->>S: Write _seen.Add(1)
    C->>S: POST /frequency delta=1
    S->>S: Read _frequency (value=2)
    S->>S: _seen.Contains(3) = false
    S->>S: Write _seen.Add(3)
    Note over S: Race condition на HashSet!
```

## ✅ Решение

### Исправленный код (FrequencyService.cs):

```csharp
namespace buggy_api_csharp.Services;

using System.Threading;

public sealed class FrequencyService
{
    // Синхронизация через lock для потокобезопасности.
    private int _frequency;
    private readonly HashSet<int> _seen = [0];
    private int? _firstRepeat;
    private readonly object _lock = new();  // Новый: монитор для синхронизации

    public async Task<(int Frequency, int? FirstRepeat)> ApplyChange(int delta)
    {
        await Task.Yield();  // Имитуем асинхронность
        
        // Критическая секция защищена lock
        lock (_lock)
        {
            var current = _frequency;              // Чтение (в рамках lock — атомарно)
            var newFrequency = current + delta;    // Вычисление
            _frequency = newFrequency;              // Запись (в рамках lock — атомарно)
            
            if (_firstRepeat is null)
            {
                if (_seen.Contains(newFrequency))
                {
                    _firstRepeat = newFrequency;
                }
                else
                {
                    _seen.Add(newFrequency);
                }
            }
            
            return (newFrequency, _firstRepeat);
        }
    }

    public (int Frequency, int SeenCount, int? FirstRepeat) GetState()
    {
        lock (_lock)  // Защита чтения
        {
            return (_frequency, _seen.Count, _firstRepeat);
        }
    }

    public void ResetState()
    {
        lock (_lock)  // Защита записи
        {
            _frequency = 0;
            _seen.Clear();
            _seen.Add(0);
            _firstRepeat = null;
        }
    }
}
```

### Почему это работает:

1. **`lock` создаёт memory barrier** при входе и выходе из критической секции
2. **Вся логика внутри lock выполняется атомарно** относительно других потоков
3. **`_seen` и `_firstRepeat` защищены тем же монитором** — один монитор = взаимное исключение
4. **Изменения видны всем потокам сразу** при выходе из lock (memory reordering не происходит)

## 🧪 Проверка

```bash
# 1. Запустите сервер
dotnet run

# 2. Сбросим состояние
curl -X POST http://localhost:5000/frequency/reset

# 3. Проведём конкурентные запросы
for i in {1..10}; do
  curl -X POST http://localhost:5107/frequency -d '{"delta":1}' &
done
wait

# 4. Проверим результат
curl http://localhost:5000/frequency
# Ожидаемо: {"frequency":10,"firstRepeat":null,"seenCount":11}
```

## 📝 Что было изменено

| Файл | Изменение |
|------|-----------|
| `Services/FrequencyService.cs` | Убрал недопустимый `volatile`, добавил `lock`, добавил `_lock object` |

## 📚 Выводы

- **`volatile` в C# 10 устарел** — используйте `lock` или `Interlocked` для простых типов
- **Singleton с состоянием требует синхронизации** — если сервис мутабелен, он не thread-safe без lock
- **В асинхронном коде между `await` нужна защита** — планировщик может перекомпоновать потоки
- **`lock` проще и надёжнее** чем попытки оптимизировать с `volatile`/`MemoryBarrier`

## 🔗 Ссылки

- [C# volatile (deprecated)](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/volatile)
- [Thread safety in async methods](https://learn.microsoft.com/en-us/dotnet/standard/parallel-programming/thread-safety-in-async)