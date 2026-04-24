namespace buggy_api_csharp.Services;

public static class PathsService
{
    public static long CountPathsNaive(List<int> adapters)
    {
        if (adapters.Count == 0)
        {
            return 1;
        }

        var sortedAdapters = adapters.OrderBy(a => a).ToList();
        var target = sortedAdapters[^1] + 3;

        return CountFrom(0, sortedAdapters, target);
    }

    public static long CountPaths(List<int> adapters)
    {
        // РИСК БАГА: делегирует наивной экспоненциальной рекурсии; на больших входах возможен таймаут или переполнение стека.
        return CountPathsNaive(adapters);
    }

    private static long CountFrom(int current, List<int> remaining, int target)
    {
        if (remaining.Count == 0)
        {
            return target - current <= 3 ? 1 : 0;
        }

        long total = 0;
        for (var i = 0; i < remaining.Count; i++)
        {
            var adapter = remaining[i];
            var diff = adapter - current;

            if (diff > 3)
            {
                break;
            }

            if (diff >= 1 && diff <= 3)
            {
                // РИСК БАГА: срез списка в каждом вызове создает лишние аллокации и увеличивает стоимость рекурсии.
                total += CountFrom(adapter, remaining[(i + 1)..], target);
            }
        }

        return total;
    }
}
