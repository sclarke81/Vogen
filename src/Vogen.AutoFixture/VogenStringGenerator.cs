using System;
using System.Text;
using System.Text.RegularExpressions;
using AutoFixture.Kernel;

namespace Vogen.AutoFixture;

/// <summary>
/// Extracts string constraints from an IVogenRule&lt;string&gt; tree and generates compliant strings.
/// </summary>
public static class VogenStringGenerator
{
    /// <summary>
    /// Attempts to generate a string that satisfies the given rule.
    /// Returns null if the rule contains no recognisable string constraints.
    /// </summary>
    public static string? TryGenerate(IVogenRule<string> rule, ISpecimenContext context)
    {
        var constraints = new StringConstraints();
        CollectConstraints(rule, constraints);

        if (!constraints.HasAny)
            return null;

        return GenerateFromConstraints(constraints, context);
    }

    private static void CollectConstraints(IVogenRule<string> rule, StringConstraints constraints)
    {
        if (rule is AndRule<string> andRule)
        {
            CollectConstraints(andRule.Left, constraints);
            CollectConstraints(andRule.Right, constraints);
            return;
        }

        switch (rule)
        {
            case NotEmptyStringRule:
                constraints.NotEmpty = true;
                break;
            case MinLengthRule minLength:
                constraints.MinLength = Math.Max(constraints.MinLength ?? 0, minLength.Length);
                break;
            case MaxLengthRule maxLength:
                constraints.MaxLength = constraints.MaxLength.HasValue
                    ? Math.Min(constraints.MaxLength.Value, maxLength.Length)
                    : maxLength.Length;
                break;
            case MatchesRule matches:
                constraints.Pattern = matches.Pattern;
                break;
        }
    }

    private static string GenerateFromConstraints(StringConstraints constraints, ISpecimenContext context)
    {
        // If there's a regex pattern, generate a matching string and validate length
        if (constraints.Pattern is not null)
        {
            return GenerateFromPattern(constraints);
        }

        // Determine target length
        int minLen = constraints.MinLength ?? (constraints.NotEmpty ? 1 : 0);
        int maxLen = constraints.MaxLength ?? Math.Max(minLen + 20, 36);
        int targetLen = minLen + (maxLen - minLen) / 2; // aim for the middle

        if (targetLen == 0 && constraints.NotEmpty)
            targetLen = 1;

        return GenerateAlphanumericString(targetLen, context);
    }

    private static string GenerateAlphanumericString(int length, ISpecimenContext context)
    {
        if (length <= 0)
            return string.Empty;

        // Use AutoFixture to get a seed string, then repeat/trim to target length
        var seed = context.Resolve(typeof(string)) as string ?? "TestValue";

        if (seed.Length >= length)
            return seed[..length];

        var sb = new StringBuilder(length);
        while (sb.Length < length)
        {
            sb.Append(seed);
        }

        return sb.ToString(0, length);
    }

    private static string GenerateFromPattern(StringConstraints constraints)
    {
        // For regex patterns, generate a simple matching string.
        // This handles common patterns; for complex regexes the retry fallback still works.
        var pattern = constraints.Pattern!;

        // Try common simple patterns
        if (TryGenerateFromSimplePattern(pattern, constraints, out var result))
            return result;

        // Fallback: generate a test string that's likely to match simple patterns
        int len = constraints.MinLength ?? 8;
        return new string('a', len);
    }

    private static bool TryGenerateFromSimplePattern(string pattern, StringConstraints constraints, out string result)
    {
        result = string.Empty;

        // Handle digit patterns like ^\d{3}$ or ^\d{3}-\d{4}$
        var sb = new StringBuilder();
        int i = 0;

        // Strip anchors
        if (pattern.StartsWith("^")) i = 1;
        int end = pattern.Length;
        if (pattern.EndsWith("$")) end--;

        while (i < end)
        {
            char c = pattern[i];

            if (c == '\\' && i + 1 < end)
            {
                char next = pattern[i + 1];
                int count = 1;

                // Check for quantifier like {3}
                if (i + 2 < end && pattern[i + 2] == '{')
                {
                    var match = Regex.Match(pattern[(i + 2)..], @"^\{(\d+)\}");
                    if (match.Success)
                    {
                        count = int.Parse(match.Groups[1].Value);
                        i += 2 + match.Length;
                    }
                    else
                    {
                        i += 2;
                    }
                }
                else
                {
                    i += 2;
                }

                char fill = next switch
                {
                    'd' => '5',
                    'w' => 'a',
                    's' => ' ',
                    _ => next,
                };

                sb.Append(fill, count);
            }
            else if (c == '[' || c == '(' || c == ')' || c == '+' || c == '*' || c == '?')
            {
                // Complex pattern — bail out
                return false;
            }
            else
            {
                // Literal character
                sb.Append(c);
                i++;
            }
        }

        if (sb.Length > 0)
        {
            result = sb.ToString();

            // Ensure length constraints
            if (constraints.MinLength.HasValue && result.Length < constraints.MinLength.Value)
                result = result.PadRight(constraints.MinLength.Value, 'a');
            if (constraints.MaxLength.HasValue && result.Length > constraints.MaxLength.Value)
                result = result[..constraints.MaxLength.Value];

            return true;
        }

        return false;
    }

    private sealed class StringConstraints
    {
        public bool NotEmpty { get; set; }
        public int? MinLength { get; set; }
        public int? MaxLength { get; set; }
        public string? Pattern { get; set; }

        public bool HasAny => NotEmpty || MinLength.HasValue || MaxLength.HasValue || Pattern is not null;
    }
}
