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

        // If we have a rule, try to resolve a constrained primitive value
        object? primitiveValue = _rule != null
            ? ResolveConstrainedPrimitive(context)
            : context.Resolve(typeof(TPrimitive));

        if (primitiveValue is NoSpecimen)
        {
            return new NoSpecimen();
        }

        try
        {
            return _factoryMethod((TPrimitive)primitiveValue!);
        }
        catch (ValueObjectValidationException)
        {
            return new NoSpecimen();
        }
    }

    private object ResolveConstrainedPrimitive(ISpecimenContext context)
    {
        // Try to extract numeric bounds from the rule for RangedNumberRequest
        if (VogenRuleBoundsExtractor.TryExtractBounds<TPrimitive>(_rule!, out var min, out var max))
        {
            return context.Resolve(new RangedNumberRequest(typeof(TPrimitive), min!, max!));
        }

        // Fallback: generate a value and validate it via retry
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
}