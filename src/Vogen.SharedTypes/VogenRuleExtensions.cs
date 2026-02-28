using System;

namespace Vogen;

public static class VogenRuleExtensions
{
    extension<T>(IVogenRule<T> left)
    {
        /// <summary>
        /// Chains this rule with another using a logical AND.
        /// </summary>
        public VogenRuleAndConnector<T> And => new(left);

        /// <summary>
        /// Chains this rule with another using a logical OR.
        /// </summary>
        public VogenRuleOrConnector<T> Or => new(left);
    }

    extension<T>(VogenRuleAndConnector<T> connector) where T : IComparable<T>
    {
        public IVogenRule<T> GreaterThan(T threshold) => connector.Matching(VogenRule.GreaterThan(threshold));
        public IVogenRule<T> LessThan(T threshold) => connector.Matching(VogenRule.LessThan(threshold));
        public IVogenRule<T> GreaterThanOrEqual(T threshold) => connector.Matching(VogenRule.GreaterThanOrEqual(threshold));
        public IVogenRule<T> LessThanOrEqual(T threshold) => connector.Matching(VogenRule.LessThanOrEqual(threshold));
    }

    extension<T>(VogenRuleOrConnector<T> connector) where T : IComparable<T>
    {
        public IVogenRule<T> GreaterThan(T threshold) => connector.Matching(VogenRule.GreaterThan(threshold));
        public IVogenRule<T> LessThan(T threshold) => connector.Matching(VogenRule.LessThan(threshold));
        public IVogenRule<T> GreaterThanOrEqual(T threshold) => connector.Matching(VogenRule.GreaterThanOrEqual(threshold));
        public IVogenRule<T> LessThanOrEqual(T threshold) => connector.Matching(VogenRule.LessThanOrEqual(threshold));
    }

    extension(VogenRuleAndConnector<string> connector)
    {
        public IVogenRule<string> NotEmpty() => connector.Matching(StringRules.NotEmpty());
        public IVogenRule<string> MinLength(int length) => connector.Matching(StringRules.MinLength(length));
        public IVogenRule<string> MaxLength(int length) => connector.Matching(StringRules.MaxLength(length));
        public IVogenRule<string> Matches(string pattern) => connector.Matching(StringRules.Matches(pattern));
    }

    extension(VogenRuleOrConnector<string> connector)
    {
        public IVogenRule<string> NotEmpty() => connector.Matching(StringRules.NotEmpty());
        public IVogenRule<string> MinLength(int length) => connector.Matching(StringRules.MinLength(length));
        public IVogenRule<string> MaxLength(int length) => connector.Matching(StringRules.MaxLength(length));
        public IVogenRule<string> Matches(string pattern) => connector.Matching(StringRules.Matches(pattern));
    }
}

public readonly struct VogenRuleAndConnector<T>
{
    private readonly IVogenRule<T> _left;

    public VogenRuleAndConnector(IVogenRule<T> left) => _left = left;

    /// <summary>
    /// Combines with an arbitrary rule using logical AND.
    /// </summary>
    public IVogenRule<T> Matching(IVogenRule<T> right) => new AndRule<T>(_left, right);
}

public readonly struct VogenRuleOrConnector<T>
{
    private readonly IVogenRule<T> _left;

    public VogenRuleOrConnector(IVogenRule<T> left) => _left = left;

    /// <summary>
    /// Combines with an arbitrary rule using logical OR.
    /// </summary>
    public IVogenRule<T> Matching(IVogenRule<T> right) => new OrRule<T>(_left, right);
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