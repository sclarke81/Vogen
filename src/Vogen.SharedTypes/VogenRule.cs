using System;

namespace Vogen;

/// <summary>
/// Built-in rules for Vogen value objects that can be structurally parsed by the Test Source Generator.
/// </summary>
public static class VogenRule
{
    /// <summary>
    /// Creates a rule that ensures the value is greater than the specified threshold.
    /// </summary>
    public static IVogenRule<T> GreaterThan<T>(T threshold) where T : IComparable<T> 
        => new GreaterThanRule<T>(threshold);
        
    /// <summary>
    /// Creates a rule that ensures the value is less than the specified threshold.
    /// </summary>
    public static IVogenRule<T> LessThan<T>(T threshold) where T : IComparable<T> 
        => new LessThanRule<T>(threshold);
        
    /// <summary>
    /// Creates a rule that ensures the value is greater than or equal to the specified threshold.
    /// </summary>
    public static IVogenRule<T> GreaterThanOrEqual<T>(T threshold) where T : IComparable<T> 
        => new GreaterThanOrEqualRule<T>(threshold);
        
    /// <summary>
    /// Creates a rule that ensures the value is less than or equal to the specified threshold.
    /// </summary>
    public static IVogenRule<T> LessThanOrEqual<T>(T threshold) where T : IComparable<T> 
        => new LessThanOrEqualRule<T>(threshold);
}

public sealed class GreaterThanRule<T> : IVogenRule<T> where T : IComparable<T>
{
    public T Threshold { get; }
    public GreaterThanRule(T threshold) => Threshold = threshold;
    public Validation Validate(T value) => value.CompareTo(Threshold) > 0 
        ? Validation.Ok 
        : Validation.Invalid($"Value must be greater than {Threshold}");
}

public sealed class LessThanRule<T> : IVogenRule<T> where T : IComparable<T>
{
    public T Threshold { get; }
    public LessThanRule(T threshold) => Threshold = threshold;
    public Validation Validate(T value) => value.CompareTo(Threshold) < 0 
        ? Validation.Ok 
        : Validation.Invalid($"Value must be less than {Threshold}");
}

public sealed class GreaterThanOrEqualRule<T> : IVogenRule<T> where T : IComparable<T>
{
    public T Threshold { get; }
    public GreaterThanOrEqualRule(T threshold) => Threshold = threshold;
    public Validation Validate(T value) => value.CompareTo(Threshold) >= 0 
        ? Validation.Ok 
        : Validation.Invalid($"Value must be greater than or equal to {Threshold}");
}

public sealed class LessThanOrEqualRule<T> : IVogenRule<T> where T : IComparable<T>
{
    public T Threshold { get; }
    public LessThanOrEqualRule(T threshold) => Threshold = threshold;
    public Validation Validate(T value) => value.CompareTo(Threshold) <= 0 
        ? Validation.Ok 
        : Validation.Invalid($"Value must be less than or equal to {Threshold}");
}
