namespace Vogen;

/// <summary>
/// Describes a rule that can be applied to a Value Object for validation and test data generation.
/// </summary>
/// <typeparam name="TPrimitive">The underlying primitive type.</typeparam>
public interface IVogenRule<in TPrimitive>
{
    /// <summary>
    /// Validates the provided value against the rule.
    /// </summary>
    Validation Validate(TPrimitive value);
}