using System.Numerics;
using System.Reflection;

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

        min ??= GetStaticPropertyValue<T>("MinValue");
        max ??= GetStaticPropertyValue<T>("MaxValue");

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

        var ruleType = rule.GetType();
        if (!ruleType.IsGenericType) return;

        var genDef = ruleType.GetGenericTypeDefinition();
        var thresholdProp = ruleType.GetProperty("Threshold");
        if (thresholdProp is null) return;

        var threshold = thresholdProp.GetValue(rule);

        if (genDef == typeof(GreaterThanRule<>))
        {
            // Strict: for discrete integer types, offset by +1 to make inclusive
            min = OffsetUp(threshold);
        }
        else if (genDef == typeof(GreaterThanOrEqualRule<>))
        {
            min = threshold;
        }
        else if (genDef == typeof(LessThanRule<>))
        {
            // Strict: for discrete integer types, offset by -1 to make inclusive
            max = OffsetDown(threshold);
        }
        else if (genDef == typeof(LessThanOrEqualRule<>))
        {
            max = threshold;
        }
    }

    /// <summary>
    /// For discrete integer types, add 1 to make a strict lower bound into an inclusive one.
    /// For continuous types (float, decimal, DateTime), strict vs inclusive is meaningless.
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
    /// For discrete integer types, subtract 1 to make a strict upper bound into an inclusive one.
    /// </summary>
    private static object? OffsetDown(object? threshold) => threshold switch
    {
        int v => v - 1,
        long v => v - 1L,
        short v => (short)(v - 1),
        byte v => (byte)(v - 1),
        _ => threshold,
    };

    /// <summary>
    /// Gets a static MinValue/MaxValue from a type.
    /// Checks properties first (DateTime, DateOnly, etc.), then fields (int, long, etc.).
    /// </summary>
    private static object? GetStaticPropertyValue<T>(string name)
    {
        const BindingFlags flags = BindingFlags.Static | BindingFlags.Public;
        var type = typeof(T);

        return type.GetProperty(name, flags)?.GetValue(null)
            ?? type.GetField(name, flags)?.GetValue(null);
    }
}