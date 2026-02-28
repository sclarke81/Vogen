using System;
using AutoFixture.Kernel;

namespace Vogen.AutoFixture;

/// <summary>
/// A generic specimen builder for AutoFixture to create valid Vogen Value Objects.
/// </summary>
/// <typeparam name="TVo">The Vogen Value Object type.</typeparam>
/// <typeparam name="TPrimitive">The underlying primitive type of the Value Object.</typeparam>
public class VogenSpecimenBuilder<TVo, TPrimitive> : ISpecimenBuilder
{
    private readonly Func<TPrimitive, TVo> _factoryMethod;
    private readonly IVogenRule<TPrimitive>? _rule;

    /// <summary>
    /// Initializes a new instance of the <see cref="VogenSpecimenBuilder{TVo, TPrimitive}"/> class.
    /// </summary>
    /// <param name="factoryMethod">A delegate to the Value Object's factory method (usually From).</param>
    /// <param name="rule">An optional validation rule used to constrain generated values.</param>
    public VogenSpecimenBuilder(Func<TPrimitive, TVo> factoryMethod, IVogenRule<TPrimitive>? rule = null)
    {
        _factoryMethod = factoryMethod ?? throw new ArgumentNullException(nameof(factoryMethod));
        _rule = rule;
    }

    /// <inheritdoc />
    public object? Create(object request, ISpecimenContext context)
    {
        if (context == null) throw new ArgumentNullException(nameof(context));

        var type = request as Type;
        if (type == null || type != typeof(TVo))
        {
            return new NoSpecimen();
        }

        object? primitiveValue = _rule != null
            ? ResolveConstrainedPrimitive(context)
            : context.Resolve(typeof(TPrimitive));

        if (primitiveValue is NoSpecimen)
        {
            return new NoSpecimen();
        }

        try
        {
            return _factoryMethod((TPrimitive)primitiveValue);
        }
        catch (ValueObjectValidationException)
        {
            return new NoSpecimen();
        }
    }

    private object ResolveConstrainedPrimitive(ISpecimenContext context)
    {
        if (VogenRuleBoundsExtractor.TryExtractBounds(_rule!, out var min, out var max))
        {
            // Try date/time types first — RangedNumberRequest only supports numeric types
            var result = TryResolveDateTimeViaTicks(context, min!, max!);
            if (result is not null)
                return result;

            // Use RangedNumberRequest for numeric types
            var rangedResult = context.Resolve(new RangedNumberRequest(typeof(TPrimitive), min!, max!));
            if (rangedResult is not NoSpecimen)
                return rangedResult;
        }

        // Try string-specific generation
        if (_rule is IVogenRule<string> stringRule)
        {
            var stringResult = VogenStringGenerator.TryGenerate(stringRule, context);
            if (stringResult is not null)
                return stringResult;
        }

        // Fallback: generate values and validate via retry
        const int maxAttempts = 10;
        for (int i = 0; i < maxAttempts; i++)
        {
            var primitiveValue = context.Resolve(typeof(TPrimitive));
            if (primitiveValue is NoSpecimen)
            {
                return primitiveValue;
            }

            if (_rule!.Validate((TPrimitive)primitiveValue) == Validation.Ok)
            {
                return primitiveValue;
            }
        }

        return new NoSpecimen();
    }

    private static object? TryResolveDateTimeViaTicks(ISpecimenContext context, object min, object max)
    {
        switch (min, max)
        {
            case (DateTime dtMin, DateTime dtMax):
            {
                var ticks = (long)context.Resolve(new RangedNumberRequest(typeof(long), dtMin.Ticks, dtMax.Ticks));
                return new DateTime(ticks);
            }
            case (DateTimeOffset dtoMin, DateTimeOffset dtoMax):
            {
                var ticks = (long)context.Resolve(new RangedNumberRequest(typeof(long), dtoMin.Ticks, dtoMax.Ticks));
                return new DateTimeOffset(ticks, TimeSpan.Zero);
            }
            case (DateOnly doMin, DateOnly doMax):
            {
                var dayNumber = (int)context.Resolve(new RangedNumberRequest(typeof(int), doMin.DayNumber, doMax.DayNumber));
                return DateOnly.FromDayNumber(dayNumber);
            }
            case (TimeOnly toMin, TimeOnly toMax):
            {
                var ticks = (long)context.Resolve(new RangedNumberRequest(typeof(long), toMin.Ticks, toMax.Ticks));
                return new TimeOnly(ticks);
            }
            default:
                return null;
        }
    }
}