using System;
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
        max.Should().Be(int.MaxValue);
    }

    [Fact]
    public void BoundsExtractor_ReturnsFalseForNoKnownBounds()
    {
        var rule = new CustomRule();

        var success = VogenRuleBoundsExtractor.TryExtractBounds(rule, out _, out _);

        success.Should().BeFalse();
    }

    [Fact]
    public void Create_WithDateTimeRule_ProducesValueWithinBounds()
    {
        var minDate = new DateTime(2020, 1, 1);
        var maxDate = new DateTime(2025, 12, 31);
        var rule = VogenRule.GreaterThanOrEqual(minDate).And.LessThanOrEqual(maxDate);
        var builder = new VogenSpecimenBuilder<FakeDateTimeVo, DateTime>(v => new FakeDateTimeVo(v), rule);
        var context = new SpecimenContext(new Fixture());

        for (int i = 0; i < 20; i++)
        {
            var result = builder.Create(typeof(FakeDateTimeVo), context);

            result.Should().BeOfType<FakeDateTimeVo>();
            var value = ((FakeDateTimeVo)result!).Value;
            value.Should().BeOnOrAfter(minDate).And.BeOnOrBefore(maxDate);
        }
    }

    [Fact]
    public void Create_WithDateOnlyRule_ProducesValueWithinBounds()
    {
        var minDate = new DateOnly(2020, 1, 1);
        var maxDate = new DateOnly(2025, 12, 31);
        var rule = VogenRule.GreaterThanOrEqual(minDate).And.LessThanOrEqual(maxDate);
        var builder = new VogenSpecimenBuilder<FakeDateOnlyVo, DateOnly>(v => new FakeDateOnlyVo(v), rule);
        var context = new SpecimenContext(new Fixture());

        for (int i = 0; i < 20; i++)
        {
            var result = builder.Create(typeof(FakeDateOnlyVo), context);

            result.Should().BeOfType<FakeDateOnlyVo>();
            var value = ((FakeDateOnlyVo)result!).Value;
            value.Should().BeOnOrAfter(minDate).And.BeOnOrBefore(maxDate);
        }
    }

    [Fact]
    public void BoundsExtractor_ExtractsDateTimeBoundsWithDefaults()
    {
        var minDate = new DateTime(2020, 1, 1);
        var rule = VogenRule.GreaterThanOrEqual(minDate);

        var success = VogenRuleBoundsExtractor.TryExtractBounds(rule, out var min, out var max);

        success.Should().BeTrue();
        min.Should().Be(minDate);
        max.Should().Be(DateTime.MaxValue);
    }

    [Fact]
    public void StringRule_NotEmpty_ValidatesCorrectly()
    {
        var rule = StringRules.NotEmpty();

        rule.Validate("hello").Should().Be(Validation.Ok);
        rule.Validate("").Should().NotBe(Validation.Ok);
    }

    [Fact]
    public void StringRule_MinAndMaxLength_ValidatesCorrectly()
    {
        var rule = StringRules.MinLength(3).And.MaxLength(10);

        rule.Validate("abc").Should().Be(Validation.Ok);
        rule.Validate("abcdefghij").Should().Be(Validation.Ok);
        rule.Validate("ab").Should().NotBe(Validation.Ok);
        rule.Validate("abcdefghijk").Should().NotBe(Validation.Ok);
    }

    [Fact]
    public void GuidRule_NotEmpty_ValidatesCorrectly()
    {
        var rule = GuidRules.NotEmpty();

        rule.Validate(Guid.NewGuid()).Should().Be(Validation.Ok);
        rule.Validate(Guid.Empty).Should().NotBe(Validation.Ok);
    }

    [Fact]
    public void Create_WithStringMinMaxLengthRule_ProducesValidString()
    {
        var rule = StringRules.NotEmpty().And.MinLength(5).And.MaxLength(20);
        var builder = new VogenSpecimenBuilder<FakeStringVo, string>(v => new FakeStringVo(v), rule);
        var context = new SpecimenContext(new Fixture());

        for (int i = 0; i < 20; i++)
        {
            var result = builder.Create(typeof(FakeStringVo), context);

            result.Should().BeOfType<FakeStringVo>();
            var value = ((FakeStringVo)result!).Value;
            value.Should().NotBeNullOrEmpty();
            value.Length.Should().BeGreaterThanOrEqualTo(5).And.BeLessThanOrEqualTo(20);
        }
    }

    [Fact]
    public void Create_WithStringPatternRule_ProducesMatchingString()
    {
        var rule = StringRules.Matches(@"^\d{3}-\d{4}$");
        var builder = new VogenSpecimenBuilder<FakeStringVo, string>(v => new FakeStringVo(v), rule);
        var context = new SpecimenContext(new Fixture());

        var result = builder.Create(typeof(FakeStringVo), context);

        result.Should().BeOfType<FakeStringVo>();
        var value = ((FakeStringVo)result!).Value;
        value.Should().MatchRegex(@"^\d{3}-\d{4}$");
    }

    [Fact]
    public void StringGenerator_NotEmpty_ProducesNonEmptyString()
    {
        var rule = StringRules.NotEmpty();
        var context = new SpecimenContext(new Fixture());

        var result = VogenStringGenerator.TryGenerate(rule, context);

        result.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void StringGenerator_MinLength_ProducesStringOfCorrectLength()
    {
        var rule = StringRules.MinLength(10);
        var context = new SpecimenContext(new Fixture());

        var result = VogenStringGenerator.TryGenerate(rule, context);

        result.Should().NotBeNull();
        result!.Length.Should().BeGreaterThanOrEqualTo(10);
    }

    // Simple test doubles (not real Vogen VOs, but structural equivalents for testing the builder)
    private class FakeVo
    {
        public int Value { get; }
        public FakeVo(int value) => Value = value;
    }

    private class FakeDecimalVo
    {
        public decimal Value { get; }
        public FakeDecimalVo(decimal value) => Value = value;
    }

    private class FakeDateTimeVo
    {
        public DateTime Value { get; }
        public FakeDateTimeVo(DateTime value) => Value = value;
    }

    private class FakeDateOnlyVo
    {
        public DateOnly Value { get; }
        public FakeDateOnlyVo(DateOnly value) => Value = value;
    }

    private class FakeStringVo
    {
        public string Value { get; }
        public FakeStringVo(string value) => Value = value;
    }

    private class FakeOrder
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