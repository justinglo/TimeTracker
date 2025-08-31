namespace backend.Utilities;

public static class ValidationUtilities
{
    public static void ValidateRequiredString(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{fieldName} cannot be empty");
    }

    public static void ValidatePositiveNumber(double value, string fieldName)
    {
        if (value <= 0)
            throw new ArgumentException($"{fieldName} must be greater than 0");
    }

    public static void ValidatePositiveNumber(int value, string fieldName)
    {
        if (value <= 0)
            throw new ArgumentException($"{fieldName} must be greater than 0");
    }

    public static void ValidateDate(string date, string fieldName)
    {
        if (!DateTime.TryParse(date, out _))
            throw new ArgumentException($"{fieldName} must be a valid date");
    }

    public static void ValidateEnum<T>(string value, string fieldName) where T : struct
    {
        if (!Enum.TryParse<T>(value, out _))
            throw new ArgumentException($"{fieldName} must be a valid {typeof(T).Name}");
    }

    public static void ValidateId(string id, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException($"{fieldName} cannot be empty");
        
        if (!Guid.TryParse(id, out _))
            throw new ArgumentException($"{fieldName} must be a valid GUID");
    }
}
