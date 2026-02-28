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

    /// <summary>
    /// Initializes a new instance of the <see cref="VogenSpecimenBuilder{TVo, TPrimitive}"/> class.
    /// </summary>
    /// <param name="factoryMethod">A delegate to the Value Object's factory method (usually From).</param>
    public VogenSpecimenBuilder(Func<TPrimitive, TVo> factoryMethod)
    {
        _factoryMethod = factoryMethod ?? throw new ArgumentNullException(nameof(factoryMethod));
    }

    /// <inheritdoc />
    public object? Create(object request, ISpecimenContext context)
    {
        if (context == null) throw new ArgumentNullException(nameof(context));

        // Let AutoFixture create the primitive value based on its current context and rules
        var type = request as Type;
        if (type == null || type != typeof(TVo))
        {
            return new NoSpecimen();
        }

        var primitiveValue = context.Resolve(typeof(TPrimitive));
        if (primitiveValue is NoSpecimen)
        {
            return new NoSpecimen();
        }

        try
        {
            // Try to create the VO. If validation fails, AutoFixture will naturally catch the exception 
            // if we are using rules, or we can handle it. For Phase 1, we just return the result of From().
            return _factoryMethod((TPrimitive)primitiveValue);
        }
        catch (ValueObjectValidationException)
        {
            // If it fails validation, AutoFixture allows returning NoSpecimen to try another route,
            // but realistically we should be feeding it constrained requests (Phase 2).
            return new NoSpecimen();
        }
    }
}
