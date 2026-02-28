using Microsoft.CodeAnalysis;

namespace Vogen;

internal static class GenerateCodeForCallingValidation
{
    public static string CallWhenDeserializingAndCheckStrictnessFlag(VoWorkItem workItem, string throwingMethod = "ThrowHelper.ThrowWhenValidationFails")
    {
        if (!workItem.Config.DeserializationStrictness.HasFlag(DeserializationStrictness.RunMyValidationMethod))
        {
            return string.Empty;
        }

        return CallAndThrowIfRequired(workItem, throwingMethod);
    }

    public static string CallAndThrowIfRequired(VoWorkItem workItem, string throwingMethod =  "ThrowHelper.ThrowWhenValidationFails")
    {
        string? validationCall = BuildValidationCall(workItem, "value");

        if (validationCall is not null)
        {
            return $$"""
                     var validation = {{validationCall}};
                     if (validation != global::Vogen.Validation.Ok)
                     {
                         {{throwingMethod}}(validation);
                     }

                     """;
        }

        return string.Empty;
    }

    public static string CallAndReturnFalseIfNeeded(VoWorkItem workItem)
    {
        string? validationCall = BuildValidationCall(workItem, "value");

        if (validationCall is not null)
        {
            return @$"var validation = {validationCall};
            if (validation != global::Vogen.Validation.Ok)
            {{
                vo = default!;
                return false;
            }}
";
        }

        return string.Empty;
    }

    public static string CallAndReturnValueObjectOrErrorIfNeeded(SyntaxToken className, VoWorkItem workItem)
    {
        string? validationCall = BuildValidationCall(workItem, "value");

        if (validationCall is not null)
        {
            return @$"var validation = {validationCall};
            if (validation != global::Vogen.Validation.Ok)
            {{
                return new global::Vogen.ValueObjectOrError<{className}>(validation);
            }}
";
        }

        return string.Empty;
    }

    /// <summary>
    /// Builds the expression that calls validation. Returns null if no validation is configured.
    /// </summary>
    private static string? BuildValidationCall(VoWorkItem workItem, string parameterName)
    {
        if (workItem.ValidateMethod is not null)
        {
            return $"{workItem.TypeToAugment.Identifier}.{workItem.ValidateMethod.Identifier.Value}({parameterName})";
        }

        if (workItem.HasVogenRuleField)
        {
            return $"{workItem.TypeToAugment.Identifier}.Rule.Validate({parameterName})";
        }

        return null;
    }
}