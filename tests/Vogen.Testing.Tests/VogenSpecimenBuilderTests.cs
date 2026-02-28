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
        // Arrange: a simple factory that wraps an int
        var builder = new VogenSpecimenBuilder<FakeVo, int>(v => new FakeVo(v));
        var context = new SpecimenContext(new Fixture());

        // Act
        var result = builder.Create(typeof(FakeVo), context);

        // Assert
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

    // Simple test doubles (not real Vogen VOs, but structural equivalents for testing the builder)
    public class FakeVo
    {
        public int Value { get; }
        public FakeVo(int value) => Value = value;
    }

    public class FakeOrder
    {
        public FakeVo Id { get; set; } = null!;
        public string Name { get; set; } = null!;
    }
}
