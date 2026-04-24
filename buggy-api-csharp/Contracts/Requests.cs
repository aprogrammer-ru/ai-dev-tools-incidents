using System.ComponentModel.DataAnnotations;

namespace buggy_api_csharp.Contracts;

public sealed record FuelRequest(
    [property: Range(1, int.MaxValue)] int Mass,
    bool Recursive = false);

public sealed record PathsRequest(
    // РИСК БАГА: нет валидации отрицательных/дублирующихся адаптеров, что может привести к некорректному числу путей.
    [property: Required] List<int> Adapters);

public sealed record FrequencyRequest(int Delta);
