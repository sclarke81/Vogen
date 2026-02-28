namespace Vogen.AutoFixture;

/// <summary>
/// Extracts numeric bounds from known IVogenRule implementations for AutoFixture's RangedNumberRequest.
/// </summary>
public static class VogenRuleBoundsExtractor
{
    public static bool TryExtractBounds<T>(IVogenRule<T> rule, out object? min, out object? max)
    {
        min = null;
        max = null;

        CollectBounds(rule, ref min, ref max);

        if (min is null && max is null)
        {
            return false;
        }

        min ??= GetDefaultMin<T>();
        max ??= GetDefaultMax<T>();

        return min is not null && max is not null;
    }

    private static void CollectBounds<T>(IVogenRule<T> rule, ref object? min, ref object? max)
    {
        if (rule is AndRule<T> andRule)
        {
            CollectBounds(andRule.Left, ref min, ref max);
            CollectBounds(andRule.Right, ref min, ref max);
            return;
        }

        // Use runtime type inspection to avoid IComparable<T> constraint issues.
        // The concrete rule types have a public Threshold property we can read.
        var ruleType = rule.GetType();
        if (!ruleType.IsGenericType) return;

        var genDef = ruleType.GetGenericTypeDefinition();
        var thresholdProp = ruleType.GetProperty("Threshold");
        if (thresholdProp is null) return;

        var threshold = thresholdProp.GetValue(rule);

        if (genDef == typeof(GreaterThanRule<>))
        {
            // Strict: value must be > threshold, so offset by 1 for integer types
            min = OffsetUp(threshold);
        }
        else if (genDef == typeof(GreaterThanOrEqualRule<>))
        {
            min = threshold;
        }
        else if (genDef == typeof(LessThanRule<>))
        {
            // Strict: value must be < threshold, so offset by -1 for integer types
            max = OffsetDown(threshold);
        }
        else if (genDef == typeof(LessThanOrEqualRule<>))
        {
            max = threshold;
        }
    }

    /// <summary>
    /// For integer types, add 1 to make a strict lower bound into an inclusive one.
    /// For floating-point/decimal, just use the threshold (AutoFixture will produce values above it).
    /// </summary>
    private static object? OffsetUp(object? threshold) => threshold switch
    {
        int v => v + 1,
        long v => v + 1L,
        short v => (short)(v + 1),
        byte v => (byte)(v + 1),
        _ => threshold,
    };

    /// <summary>
    /// For integer types, subtract 1 to make a strict upper bound into an inclusive one.
    /// </summary>
    private static object? OffsetDown(object? threshold) => threshold switch
    {
        int v => v - 1,
        long v => v - 1L,
        short v => (short)(v - 1),
        byte v => (byte)(v - 1),
        _ => threshold,
    };

    private static object? GetDefaultMin<T>()
    {
        var type = typeof(T);

        if (type == typeof(int)) return 1;
        if (type == typeof(long)) return 1L;
        if (type == typeof(short)) return (short)1;
        if (type == typeof(byte)) return (byte)1;
        if (type == typeof(double)) return 1.0;
        if (type == typeof(float)) return 1.0f;
        if (type == typeof(decimal)) return 1.0m;

        return null;
    }

    private static object? GetDefaultMax<T>()
    {
        var type = typeof(T);

        if (type == typeof(int)) return 1000;
        if (type == typeof(long)) return 1000L;
        if (type == typeof(short)) return (short)1000;
        if (type == typeof(byte)) return (byte)255;
        if (type == typeof(double)) return 1000.0;
        if (type == typeof(float)) return 1000.0f;
        if (type == typeof(decimal)) return 1000.0m;

        return null;
    }
}