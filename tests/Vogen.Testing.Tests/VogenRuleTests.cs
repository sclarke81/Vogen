using System;
using FluentAssertions;
using Xunit;

namespace Vogen.Testing.Tests;

public class VogenRuleTests
{
    [Fact]
    public void GreaterThan_ValidValue_ReturnsOk()
    {
        var rule = VogenRule.GreaterThan(0);
        
        var result = rule.Validate(5);
        
        result.Should().Be(Validation.Ok);
    }

    [Fact]
    public void GreaterThan_InvalidValue_ReturnsInvalid()
    {
        var rule = VogenRule.GreaterThan(0);
        
        var result = rule.Validate(-1);
        
        result.Should().NotBe(Validation.Ok);
    }

    [Fact]
    public void GreaterThan_BoundaryValue_ReturnsInvalid()
    {
        var rule = VogenRule.GreaterThan(0);
        
        var result = rule.Validate(0);
        
        result.Should().NotBe(Validation.Ok);
    }

    [Fact]
    public void LessThan_ValidValue_ReturnsOk()
    {
        var rule = VogenRule.LessThan(100);
        
        var result = rule.Validate(50);
        
        result.Should().Be(Validation.Ok);
    }

    [Fact]
    public void LessThan_InvalidValue_ReturnsInvalid()
    {
        var rule = VogenRule.LessThan(100);
        
        var result = rule.Validate(200);
        
        result.Should().NotBe(Validation.Ok);
    }

    [Fact]
    public void LessThan_BoundaryValue_ReturnsInvalid()
    {
        var rule = VogenRule.LessThan(100);
        
        var result = rule.Validate(100);
        
        result.Should().NotBe(Validation.Ok);
    }

    [Fact]
    public void GreaterThanOrEqual_BoundaryValue_ReturnsOk()
    {
        var rule = VogenRule.GreaterThanOrEqual(0);
        
        var result = rule.Validate(0);
        
        result.Should().Be(Validation.Ok);
    }

    [Fact]
    public void LessThanOrEqual_BoundaryValue_ReturnsOk()
    {
        var rule = VogenRule.LessThanOrEqual(100);
        
        var result = rule.Validate(100);
        
        result.Should().Be(Validation.Ok);
    }

    [Fact]
    public void CompositeRule_AndChain_ValidatesCorrectly()
    {
        var rule = VogenRule.GreaterThan(0).AndLessThan(120);
        
        rule.Validate(50).Should().Be(Validation.Ok);
        rule.Validate(0).Should().NotBe(Validation.Ok);
        rule.Validate(120).Should().NotBe(Validation.Ok);
        rule.Validate(-5).Should().NotBe(Validation.Ok);
        rule.Validate(200).Should().NotBe(Validation.Ok);
    }

    [Fact]
    public void CompositeRule_OrChain_ValidatesCorrectly()
    {
        // Value must be less than 10 OR greater than 100
        var rule = VogenRule.LessThan(10).Or(VogenRule.GreaterThan(100));
        
        rule.Validate(5).Should().Be(Validation.Ok);
        rule.Validate(150).Should().Be(Validation.Ok);
        rule.Validate(50).Should().NotBe(Validation.Ok);
    }

    [Fact]
    public void DecimalRule_WorksWithNonAttributeTypes()
    {
        var rule = VogenRule.GreaterThan(0.0m).AndLessThan(999.99m);
        
        rule.Validate(100.50m).Should().Be(Validation.Ok);
        rule.Validate(0m).Should().NotBe(Validation.Ok);
        rule.Validate(1000m).Should().NotBe(Validation.Ok);
    }

    [Fact]
    public void DateTimeRule_WorksWithNonAttributeTypes()
    {
        var minDate = new DateTime(2000, 1, 1);
        var maxDate = new DateTime(2030, 12, 31);
        var rule = VogenRule.GreaterThanOrEqual(minDate).AndLessThanOrEqual(maxDate);
        
        rule.Validate(new DateTime(2025, 6, 15)).Should().Be(Validation.Ok);
        rule.Validate(new DateTime(1999, 12, 31)).Should().NotBe(Validation.Ok);
        rule.Validate(new DateTime(2031, 1, 1)).Should().NotBe(Validation.Ok);
    }
}
