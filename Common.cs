using System;

public static class Common
{
    public static void Log(string message)
    {
        Console.WriteLine($"[LOG] {ToSafeString(message)}");
    }

    public static bool IsNullOrWhiteSpace(string? value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    public static string ToSafeString(object? value)
    {
        return value?.ToString() ?? string.Empty;
    }

    public static int Clamp(int value, int min, int max)
    {
        if (min > max)
        {
            throw new ArgumentException("min cannot be greater than max.");
        }

        if (value < min)
        {
            return min;
        }

        if (value > max)
        {
            return max;
        }

        return value;
    }

    public static string ReverseString(string input)
    {
        if (input is null)
        {
            throw new ArgumentNullException(nameof(input));
        }

        char[] chars = input.ToCharArray();
        Array.Reverse(chars);
        return new string(chars);
    }

    public static string LogAndEncode(string input)
    {
        if (input is null)
        {
            throw new ArgumentNullException(nameof(input));
        }

        Log($"Input: {input}");
        string encoded = ReverseString(input);
        Log($"Encoded: {encoded}");
        return encoded;
    }
}
