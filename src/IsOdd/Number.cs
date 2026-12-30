using System.Numerics;

namespace IsOdd;

/// <summary>Parity checks for integers.</summary>
public static class Number
{
    /// <summary>Returns <see langword="true"/> when <paramref name="value"/> is odd.</summary>
    public static bool IsOdd<T>(T value) where T : IBinaryInteger<T> => T.IsOddInteger(value);
}
