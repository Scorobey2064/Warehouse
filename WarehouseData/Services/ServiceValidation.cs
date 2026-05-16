namespace WarehouseData.Services;

internal static class ServiceValidation
{
    public static string Required(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ValidationException($"Поле '{fieldName}' не может быть пустым.");
        }

        return value.Trim();
    }

    public static void Range(decimal value, decimal min, decimal max, string fieldName)
    {
        if (value < min || value > max)
        {
            throw new ValidationException($"Поле '{fieldName}' должно быть в диапазоне от {min} до {max}.");
        }
    }

    public static void NonNegative(decimal value, string fieldName)
    {
        if (value < 0)
        {
            throw new ValidationException($"Поле '{fieldName}' не может быть отрицательным.");
        }
    }

    public static void NonNegative(int value, string fieldName)
    {
        if (value < 0)
        {
            throw new ValidationException($"Поле '{fieldName}' не может быть отрицательным.");
        }
    }

    public static void Positive(int value, string fieldName)
    {
        if (value <= 0)
        {
            throw new ValidationException($"Поле '{fieldName}' должно быть больше нуля.");
        }
    }
}
