using System;

namespace Vogen;

public static class VogenRuleExtensions
{
    extension<T>(IVogenRule<T> left)
    {
        /// <summary>
        /// Combines two rules with a logical AND.
        /// </summary>
        public IVogenRule<T> And(IVogenRule<T> right) => new AndRule<T>(left, right);

        /// <summary>
        /// Combines two rules with a logical OR.
        /// </summary>
        public IVogenRule<T> Or(IVogenRule<T> right) => new OrRule<T>(left, right);
    }

    extension<T>(IVogenRule<T> left) where T : IComparable<T>
    {
        public IVogenRule<T> AndLessThan(T threshold) => left.And(VogenRule.LessThan(threshold));
        public IVogenRule<T> AndLessThanOrEqual(T threshold) => left.And(VogenRule.LessThanOrEqual(threshold));
        public IVogenRule<T> AndGreaterThan(T threshold) => left.And(VogenRule.GreaterThan(threshold));
        public IVogenRule<T> AndGreaterThanOrEqual(T threshold) => left.And(VogenRule.GreaterThanOrEqual(threshold));
    }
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