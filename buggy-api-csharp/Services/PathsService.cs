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

        // РИСК БАГА: делегирует наивной экспоненциальной рекурсии; на больших входах возможен таймаут или переполнение стека.
        return CountFrom(0, sortedAdapters, target);
    }

    public static long CountPaths(List<int> adapters)
    {
        // РИСКОМ БАГА: оригинальная реализация использовала экспоненциальную O(n!) рекурсию.
        // Исправленная версия использует динамическое программирование O(n²).
        if (adapters.Count == 0)
        {
            return 1;
        }

        var sortedAdapters = adapters.OrderBy(a => a).ToList();
        var target = sortedAdapters[^1] + 3;

        // Используем DP: dp[i] = количество путей из sortedAdapters[i] до target
        var n = sortedAdapters.Count;
        var dp = new long[n];

        // Базовый случай: последний адаптер
        if (target - sortedAdapters[n - 1] <= 3)
        {
            dp[n - 1] = 1;
        }

        // Заполняем dp таблицу в обратном порядке
        for (var i = n - 2; i >= 0; i--)
        {
            long count = 0;
            for (var j = i + 1; j < n; j++)
            {
                var diff = sortedAdapters[j] - sortedAdapters[i];
                
                // Если разница слишком большая, дальше проверять нет смысла (отсортированный список)
                if (diff > 3)
                {
                    break;
                }

                // Если разница в диапазоне [1, 3], можно использовать следующий адаптер
                if (diff >= 1 && diff <= 3)
                {
                    count += dp[j];
                }
            }
            
            // Если текущий адаптер может дойти до target напрямую
            if (target - sortedAdapters[i] <= 3)
            {
                count += 1;
            }
            
            dp[i] = count;
        }

        return dp[0];
    }

    // Демонстрационная версия с рекурсией для наглядности проблемы (O(n!) сложность)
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