using System;
using System.Text.RegularExpressions;

namespace Vogen;

/// <summary>
/// Built-in string validation rules for Vogen value objects.
/// </summary>
public static class StringRules
{
    /// <summary>
    /// Creates a rule that ensures a string is not null or empty.
    /// </summary>
    public static IVogenRule<string> NotEmpty() => new NotEmptyStringRule();

    /// <summary>
    /// Creates a rule that ensures a string has at least the specified length.
    /// </summary>
    public static IVogenRule<string> MinLength(int length) => new MinLengthRule(length);

    /// <summary>
    /// Creates a rule that ensures a string has at most the specified length.
    /// </summary>
    public static IVogenRule<string> MaxLength(int length) => new MaxLengthRule(length);

    /// <summary>
    /// Creates a rule that ensures a string matches the specified regular expression.
    /// </summary>
    public static IVogenRule<string> Matches(string pattern) => new MatchesRule(pattern);
}

public sealed class NotEmptyStringRule : IVogenRule<string>
{
    public Validation Validate(string value) =>
        !string.IsNullOrEmpty(value)
            ? Validation.Ok
            : Validation.Invalid("Value must not be empty");
}

public sealed class MinLengthRule : IVogenRule<string>
{
    public int Length { get; }
    public MinLengthRule(int length) => Length = length;

    public Validation Validate(string value) =>
        value?.Length >= Length
            ? Validation.Ok
            : Validation.Invalid($"Value must be at least {Length} characters");
}

public sealed class MaxLengthRule : IVogenRule<string>
{
    public int Length { get; }
    public MaxLengthRule(int length) => Length = length;

    public Validation Validate(string value) =>
        value?.Length <= Length
            ? Validation.Ok
            : Validation.Invalid($"Value must be at most {Length} characters");
}

public sealed class MatchesRule : IVogenRule<string>
{
    public string Pattern { get; }
    public MatchesRule(string pattern) => Pattern = pattern;

    public Validation Validate(string value) =>
        value != null && Regex.IsMatch(value, Pattern)
            ? Validation.Ok
            : Validation.Invalid($"Value must match pattern '{Pattern}'");
}
