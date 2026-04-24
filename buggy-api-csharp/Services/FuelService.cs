namespace buggy_api_csharp.Services;

public static class FuelService
{
    public static int CalculateFuel(int mass)
    {
        // РИСК БАГА: для малых значений массы результат может быть отрицательным; может потребоваться отсечение до нуля.
        return (mass / 3) - 2;
    }

    public static int CalculateFuelRecursive(int mass)
    {
        var fuel = CalculateFuel(mass);
        // БАГ: отсутствует базовый случай (fuel <= 0), из-за чего возможна бесконечная рекурсия и переполнение стека.
        var total = fuel + CalculateFuelRecursive(fuel);
        return total;
    }

    public static int CalculateTotalFuel(int mass, bool recursive = false)
    {
        return recursive ? CalculateFuelRecursive(mass) : CalculateFuel(mass);
    }
}
