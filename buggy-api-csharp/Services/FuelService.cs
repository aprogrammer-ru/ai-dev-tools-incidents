namespace buggy_api_csharp.Services;

public static class FuelService
{
    public static int CalculateFuel(int mass)
    {
        // Возвращаем 0, если масса <= 0, чтобы избежать дальнейшей рекурсии в отрицательные числа.
        if (mass <= 0)
        {
            return 0;
        }
        // РИСК БАГА: для малых значений массы результат может быть отрицательным; может потребоваться отсечение до нуля.
        return (mass / 3) - 2;
    }

    public static int CalculateFuelRecursive(int mass)
    {
        // Базовый случай: если масса уже 0 или отрицательна, рекурсию останавливаем.
        if (mass <= 0)
        {
            return 0;
        }

        var fuel = CalculateFuel(mass);
        
        // Если fuel уже 0, останавливаем рекурсию.
        if (fuel == 0)
        {
            return 0;
        }

        var total = fuel + CalculateFuelRecursive(fuel);
        return total;
    }

    public static int CalculateTotalFuel(int mass, bool recursive = false)
    {
        return recursive ? CalculateFuelRecursive(mass) : CalculateFuel(mass);
    }
}