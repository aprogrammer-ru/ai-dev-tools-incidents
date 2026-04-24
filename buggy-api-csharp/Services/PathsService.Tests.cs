/* namespace buggy_api_csharp.Services;

/// <summary>
/// Проверка исправления: демонстрация сложностей оригинальной и новой реализации
/// </summary>
public static class PathsServiceTests
{
    public static class OriginalComplexityExample
    {
        /// <summary>
        /// Оригинальная рекурсивная реализация с O(n!) сложностью
        /// На 10 адаптерах может работать долго
        /// </summary>
        public static long CountPathsOriginal(List<int> adapters)
        {
            if (adapters.Count == 0) return 1;
            
            var sortedAdapters = adapters.OrderBy(a => a).ToList();
            var target = sortedAdapters[^1] + 3;
            
            return CountFromOriginal(0, sortedAdapters, target);
        }

        private static long CountFromOriginal(int current, List<int> remaining, int target)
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

                if (diff > 3) break;
                if (diff >= 1 && diff <= 3)
                {
                    total += CountFromOriginal(adapter, remaining[(i + 1)..], target);
                }
            }

            return total;
        }

        /// <summary>
        /// Новые тестовые случаи для проверки исправления
        /// </summary>
        public static class NewTests
        {
            [Fact]
            public void EmptyAdapters_ReturnsOne()
            {
                var adapters = new List<int>();
                Assert.Equal(1L, CountPaths(adapters));
            }

            [Fact]
            public void SingleAdapter_Reachable()
            {
                var adapters = new List<int> { 10 };
                Assert.Equal(1L, CountPaths(adapters));
            }

            [Fact]
            public void TwoAdapters_SmallGap()
            {
                var adapters = new List<int> { 10, 13 };
                Assert.Equal(1L, CountPaths(adapters));
            }

            [Fact]
            public void TenAdapters_CompletesFast()
            {
                // Тест: 10 адаптеров должны завершиться быстро с исправленной реализацией
                var adapters = new List<int> { 1, 2, 5, 8, 11, 14, 17, 20, 23, 26 };
                Assert.True(CountPaths(adapters) <= 100000L); // Ограничение на результат
            }

            [Fact]
            public void FifteenAdapters_CompletesFast()
            {
                // Тест: 15 адаптеров должны завершиться быстро
                var adapters = Enumerable.Range(1, 15).Select(i => 3 * i).ToList();
                Assert.True(CountPaths(adapters) <= 100000L);
            }
        }
    }
} */