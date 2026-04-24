namespace buggy_api_csharp.Services;

using System.Threading;

public sealed class FrequencyService
{
    // Синхронизация через lock для потокобезопасности.
    private int _frequency;
    private readonly HashSet<int> _seen = [0];
    private int? _firstRepeat;
    private readonly object _lock = new();

    public async Task<(int Frequency, int? FirstRepeat)> ApplyChange(int delta)
    {
        // Ждём планирования (имитация асинхронной работы).
        await Task.Yield();
        
        // Критический секций защищён lock.
        await Task.Yield(); // Вторая точка планирования для реалистичности
        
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

    public (int Frequency, int SeenCount, int? FirstRepeat) GetState()
    {
        lock (_lock)
        {
            return (_frequency, _seen.Count, _firstRepeat);
        }
    }

    public void ResetState()
    {
        lock (_lock)
        {
            _frequency = 0;
            _seen.Clear();
            _seen.Add(0);
            _firstRepeat = null;
        }
    }
}
