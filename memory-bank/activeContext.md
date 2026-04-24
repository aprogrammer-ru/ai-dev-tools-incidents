# Активный контекст — Баг с частотой (frequency)

## Описание проблемы

Конечная точка `/frequency` возвращает неверные значения `frequency=5-7` вместо ожидаемых `10` при конкурентном доступе.

## Коренная причина

**Race condition (условная гонка)** в `FrequencyService`:

1. **Singleton с изменяемым состоянием** — один экземпляр обрабатывает параллельные запросы
2. **Не атомарное чтение/запись** `_frequency` между `await Task.Yield()` 
3. **Memory ordering не гарантируется** — изменения видны потокам не сразу
4. **HashSet не потокобезопасен** для конкурентного доступа

### Сценарий гонки:

```
Время    Запрос А              Запрос Б
-------- -------------------- -------------------
T1       _frequency = 10      _frequency = 10
T2       (ждёт планирования)  _frequency = 10  
T3       _frequency = 15      (ждёт планирования)
T4       _frequency = 15      пишет 15  ← ПОТЕРЯ изменения А!
```

## Решение применено

Использование `lock` для синхронизации критических секций:

```csharp
private readonly object _lock = new();

lock (_lock)
{
    // Атомарное чтение, вычисление и запись
    // Чтение, вычисление, запись теперь выполняются атомарно
    var current = _frequency;
    var newFrequency = current + delta;
    _frequency = newFrequency;
    
    // Обработка _seen и _firstRepeat
}
```

### Почему это работает

- `lock` создаёт **memory barrier** при входе и выходе из критической секции
- Все изменения в lock-секции видны всем потокам сразу
- Чтение + вычисление + запись выполняется как одна атомарная операция
- `_seen` и `_firstRepeat` защищены тем же монитором

## Исправленный код

```csharp
public async Task<(int Frequency, int? FirstRepeat)> ApplyChange(int delta)
{
    await Task.Yield();
    
    lock (_lock)
    {
        var current = _frequency;
        var newFrequency = current + delta;
        _frequency = newFrequency;
        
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
```

## Как проверить

```bash
dotnet run &
for i in {1..100}; do
  curl -X POST http://localhost:5000/frequency -d '{"delta":1}' &
done
wait
curl http://localhost:5000/frequency
```

Ожидаемый результат: `{"frequency":100,"firstRepeat":null}`