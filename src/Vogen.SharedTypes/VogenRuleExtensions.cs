using System;

namespace Vogen;

public static class VogenRuleExtensions
{
    /// <summary>
    /// Combines two rules with a logical AND.
    /// </summary>
    public static IVogenRule<T> And<T>(this IVogenRule<T> left, IVogenRule<T> right) => new AndRule<T>(left, right);

    /// <summary>
    /// Combines two rules with a logical OR.
    /// </summary>
    public static IVogenRule<T> Or<T>(this IVogenRule<T> left, IVogenRule<T> right) => new OrRule<T>(left, right);

    public static IVogenRule<T> AndLessThan<T>(this IVogenRule<T> left, T threshold) where T : IComparable<T>
        => left.And(VogenRule.LessThan(threshold));
        
    public static IVogenRule<T> AndLessThanOrEqual<T>(this IVogenRule<T> left, T threshold) where T : IComparable<T>
        => left.And(VogenRule.LessThanOrEqual(threshold));
        
    public static IVogenRule<T> AndGreaterThan<T>(this IVogenRule<T> left, T threshold) where T : IComparable<T>
        => left.And(VogenRule.GreaterThan(threshold));
        
    public static IVogenRule<T> AndGreaterThanOrEqual<T>(this IVogenRule<T> left, T threshold) where T : IComparable<T>
        => left.And(VogenRule.GreaterThanOrEqual(threshold));
}

public sealed class AndRule<T> : IVogenRule<T>
{
    public IVogenRule<T> Left { get; }
    public IVogenRule<T> Right { get; }

    public AndRule(IVogenRule<T> left, IVogenRule<T> right)
    {
        Left = left;
        Right = right;
    }

    public Validation Validate(T value)
    {
        var leftResult = Left.Validate(value);
        if (leftResult != Validation.Ok) return leftResult;
        return Right.Validate(value);
    }
}

public sealed class OrRule<T> : IVogenRule<T>
{
    public IVogenRule<T> Left { get; }
    public IVogenRule<T> Right { get; }

    public OrRule(IVogenRule<T> left, IVogenRule<T> right)
    {
        Left = left;
        Right = right;
    }

    public Validation Validate(T value)
    {
        var leftResult = Left.Validate(value);
        if (leftResult == Validation.Ok) return Validation.Ok;
        
        var rightResult = Right.Validate(value);
        if (rightResult == Validation.Ok) return Validation.Ok;
        
        return Validation.Invalid($"{leftResult.ErrorMessage} AND {rightResult.ErrorMessage}");
    }
}
