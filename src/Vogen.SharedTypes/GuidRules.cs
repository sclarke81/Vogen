using System;

namespace Vogen;

/// <summary>
/// Built-in Guid validation rules for Vogen value objects.
/// </summary>
public static class GuidRules
{
    /// <summary>
    /// Creates a rule that ensures a Guid is not empty (Guid.Empty).
    /// </summary>
    public static IVogenRule<Guid> NotEmpty() => new NotEmptyGuidRule();
}

public sealed class NotEmptyGuidRule : IVogenRule<Guid>
{
    public Validation Validate(Guid value) =>
        value != Guid.Empty
            ? Validation.Ok
            : Validation.Invalid("Value must not be an empty Guid");
}
