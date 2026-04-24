namespace buggy_api_csharp.Services;

public sealed class FrequencyService
{
    // РИСК БАГА: singleton хранит изменяемое общее состояние и вызывается конкурентными запросами.
    private int _frequency;
    private HashSet<int> _seen = [0];
    private int? _firstRepeat;

    public async Task<(int Frequency, int? FirstRepeat)> ApplyChange(int delta)
    {
        var current = _frequency;

        // РИСК БАГА: async yield в этом месте повышает вероятность гонки между чтением и записью _frequency.
        await Task.Yield();

        var newFrequency = current + delta;

        // РИСК БАГА: дополнительная точка планирования увеличивает шанс потерянных обновлений при конкурентном доступе.
        await Task.Yield();

        _frequency = newFrequency;

        if (_firstRepeat is null)
        {
            // РИСК БАГА: HashSet не потокобезопасен для конкурентного чтения/записи из нескольких запросов.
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

    public (int Frequency, int SeenCount, int? FirstRepeat) GetState()
    {
        return (_frequency, _seen.Count, _firstRepeat);
    }

    public void ResetState()
    {
        _frequency = 0;
        _seen = [0];
        _firstRepeat = null;
    }
}
