using AutoFixture;
using AutoFixture.Kernel;
using FluentAssertions;
using Vogen.AutoFixture;
using Xunit;

namespace Vogen.Testing.Tests;

public class VogenSpecimenBuilderTests
{
    [Fact]
    public void Create_WhenRequestIsMatchingType_ReturnsCreatedVo()
    {
        var builder = new VogenSpecimenBuilder<FakeVo, int>(v => new FakeVo(v));
        var context = new SpecimenContext(new Fixture());

        var result = builder.Create(typeof(FakeVo), context);

        result.Should().BeOfType<FakeVo>();
        ((FakeVo)result!).Value.Should().NotBe(0); // AutoFixture generates a non-zero int
    }

    [Fact]
    public void Create_WhenRequestIsWrongType_ReturnsNoSpecimen()
    {
        var builder = new VogenSpecimenBuilder<FakeVo, int>(v => new FakeVo(v));
        var context = new SpecimenContext(new Fixture());

        var result = builder.Create(typeof(string), context);

        result.Should().BeOfType<NoSpecimen>();
    }

    [Fact]
    public void Create_WhenRequestIsNotAType_ReturnsNoSpecimen()
    {
        var builder = new VogenSpecimenBuilder<FakeVo, int>(v => new FakeVo(v));
        var context = new SpecimenContext(new Fixture());

        var result = builder.Create("not a type", context);

        result.Should().BeOfType<NoSpecimen>();
    }

    [Fact]
    public void Fixture_WithCustomization_CanCreateVo()
    {
        var fixture = new Fixture();
        fixture.Customizations.Add(new VogenSpecimenBuilder<FakeVo, int>(v => new FakeVo(v)));

        var vo = fixture.Create<FakeVo>();

        vo.Should().NotBeNull();
        vo.Value.Should().NotBe(0);
    }

    [Fact]
    public void Fixture_WithCustomization_CanCreateComplexTypeContainingVo()
    {
        var fixture = new Fixture();
        fixture.Customizations.Add(new VogenSpecimenBuilder<FakeVo, int>(v => new FakeVo(v)));

        var order = fixture.Create<FakeOrder>();

        order.Should().NotBeNull();
        order.Id.Should().NotBeNull();
        order.Id.Value.Should().NotBe(0);
        order.Name.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Create_WithRule_ProducesValueWithinBounds()
    {
        var rule = VogenRule.GreaterThan(10).And.LessThan(50);
        var builder = new VogenSpecimenBuilder<FakeVo, int>(v => new FakeVo(v), rule);
        var context = new SpecimenContext(new Fixture());

        for (int i = 0; i < 20; i++)
        {
            var result = builder.Create(typeof(FakeVo), context);

            result.Should().BeOfType<FakeVo>();
            var value = ((FakeVo)result!).Value;
            value.Should().BeGreaterThan(10).And.BeLessThan(50);
        }
    }

    [Fact]
    public void Create_WithDecimalRule_ProducesValueWithinBounds()
    {
        var rule = VogenRule.GreaterThanOrEqual(1.0m).And.LessThanOrEqual(100.0m);
        var builder = new VogenSpecimenBuilder<FakeDecimalVo, decimal>(v => new FakeDecimalVo(v), rule);
        var context = new SpecimenContext(new Fixture());

        for (int i = 0; i < 20; i++)
        {
            var result = builder.Create(typeof(FakeDecimalVo), context);

            result.Should().BeOfType<FakeDecimalVo>();
            var value = ((FakeDecimalVo)result!).Value;
            value.Should().BeGreaterThanOrEqualTo(1.0m).And.BeLessThanOrEqualTo(100.0m);
        }
    }

    [Fact]
    public void BoundsExtractor_ExtractsBoundsFromAndRule()
    {
        var rule = VogenRule.GreaterThan(5).And.LessThan(100);

        var success = VogenRuleBoundsExtractor.TryExtractBounds(rule, out var min, out var max);

        success.Should().BeTrue();
        // GreaterThan(5) offsets to 6 for inclusive bound
        min.Should().Be(6);
        // LessThan(100) offsets to 99 for inclusive bound
        max.Should().Be(99);
    }

    [Fact]
    public void BoundsExtractor_ExtractsSingleBoundWithDefault()
    {
        var rule = VogenRule.GreaterThan(10);

        var success = VogenRuleBoundsExtractor.TryExtractBounds(rule, out var min, out var max);

        success.Should().BeTrue();
        // GreaterThan(10) offsets to 11 for inclusive bound
        min.Should().Be(11);
        max.Should().Be(1000); // default max for int
    }

    [Fact]
    public void BoundsExtractor_ReturnsFalseForNoKnownBounds()
    {
        // A custom rule with no recognisable bounds
        var rule = new CustomRule();

        var success = VogenRuleBoundsExtractor.TryExtractBounds<int>(rule, out _, out _);

        success.Should().BeFalse();
    }

    // Simple test doubles (not real Vogen VOs, but structural equivalents for testing the builder)
    public class FakeVo
    {
        public int Value { get; }
        public FakeVo(int value) => Value = value;
    }

    public class FakeDecimalVo
    {
        public decimal Value { get; }
        public FakeDecimalVo(decimal value) => Value = value;
    }

    public class FakeOrder
    {
        public FakeVo Id { get; set; } = null!;
        public string Name { get; set; } = null!;
    }

    private class CustomRule : IVogenRule<int>
    {
        public Validation Validate(int value) => value % 2 == 0
            ? Validation.Ok
            : Validation.Invalid("Must be even");
    }
}