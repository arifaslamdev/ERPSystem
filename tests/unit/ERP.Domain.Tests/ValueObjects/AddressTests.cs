using FluentAssertions;
using ERP.Domain.ValueObjects;
using Xunit;

namespace ERP.Domain.Tests.ValueObjects;

public class AddressTests
{
    // ========================================================================
    // Creation
    // ========================================================================

    [Fact]
    public void Create_WithAllFields_ShouldSucceed()
    {
        // Arrange & Act
        var address = new Address(
            "100 Industrial Blvd",
            "Springfield",
            "IL",
            "US",
            "62701"
        );

        // Assert
        address.Street.Should().Be("100 Industrial Blvd");
        address.City.Should().Be("Springfield");
        address.State.Should().Be("IL");
        address.ZipCode.Should().Be("62701");
        address.Country.Should().Be("US");
    }

    [Fact]
    public void Create_WithMinimalFields_ShouldSucceed()
    {
        // Arrange & Act - only required fields
        var address = new Address(
            "123 Main St",
            "Anytown",
            "CA",
            "US",
            "90210"
        );

        // Assert
        address.Street.Should().Be("123 Main St");
        address.City.Should().Be("Anytown");
    }

    // ========================================================================
    // Validation - Required Fields
    // ========================================================================

    [Fact]
    public void Create_WithNullStreet_ShouldThrowArgumentException()
    {
        // Arrange
        var act = () => new Address(
            null!,
            "Springfield",
            "IL",
            "US",
            "62701"
        );

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithEmptyStreet_ShouldThrowArgumentException()
    {
        // Arrange
        var act = () => new Address(
            string.Empty,
            "Springfield",
            "IL",
            "US",
            "62701"
        );

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithNullCity_ShouldThrowArgumentException()
    {
        // Arrange
        var act = () => new Address(
            "100 Industrial Blvd",
            null!,
            "IL",
            "US",
            "62701"
        );

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithEmptyCity_ShouldThrowArgumentException()
    {
        // Arrange
        var act = () => new Address(
            "100 Industrial Blvd",
            string.Empty,
            "IL",
            "US",
            "62701"
        );

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithNullCountry_ShouldThrowArgumentException()
    {
        // Arrange
        var act = () => new Address(
            "100 Industrial Blvd",
            "Springfield",
            "IL",
            null!,
            "62701"
        );

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithEmptyZipCode_ShouldThrowArgumentException()
    {
        // Arrange
        var act = () => new Address(
            "100 Industrial Blvd",
            "Springfield",
            "IL",
            "US",
            string.Empty
        );

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    // ========================================================================
    // Equality
    // ========================================================================

    [Fact]
    public void Equals_SameAddress_ShouldBeEqual()
    {
        // Arrange
        var a = new Address("100 Main St", "Springfield", "IL", "US", "62701");
        var b = new Address("100 Main St", "Springfield", "IL", "US", "62701");

        // Assert
        a.Should().Be(b);
        a.GetHashCode().Should().Be(b.GetHashCode());
    }

    [Fact]
    public void Equals_DifferentStreet_ShouldNotBeEqual()
    {
        // Arrange
        var a = new Address("100 Main St", "Springfield", "IL", "US", "62701");
        var b = new Address("200 Oak Ave", "Springfield", "IL", "US", "62701");

        // Assert
        a.Should().NotBe(b);
    }

    [Fact]
    public void Equals_DifferentCity_ShouldNotBeEqual()
    {
        // Arrange
        var a = new Address("100 Main St", "Springfield", "IL", "US", "62701");
        var b = new Address("100 Main St", "Chicago", "IL", "US", "62701");

        // Assert
        a.Should().NotBe(b);
    }

    [Fact]
    public void Equals_DifferentZipCode_ShouldNotBeEqual()
    {
        // Arrange
        var a = new Address("100 Main St", "Springfield", "IL", "US", "62701");
        var b = new Address("100 Main St", "Springfield", "IL", "US", "62702");

        // Assert
        a.Should().NotBe(b);
    }

    [Fact]
    public void Equals_Null_ShouldNotBeEqual()
    {
        // Arrange
        var address = new Address("100 Main St", "Springfield", "IL", "US", "62701");

        // Assert
        address.Equals(null).Should().BeFalse();
    }

    // ========================================================================
    // With- Methods (Immutable Mutations)
    // ========================================================================

    [Fact]
    public void WithStreet_ShouldReturnNewAddressWithUpdatedStreet()
    {
        // Arrange
        var original = new Address("100 Main St", "Springfield", "IL", "US", "62701");

        // Act
        var updated = original.WithStreet("200 Oak Ave");

        // Assert
        updated.Street.Should().Be("200 Oak Ave");
        updated.City.Should().Be("Springfield");
        updated.State.Should().Be("IL");
        updated.ZipCode.Should().Be("62701");
        updated.Country.Should().Be("US");

        // Original should be unchanged (immutability)
        original.Street.Should().Be("100 Main St");
    }

    [Fact]
    public void WithCity_ShouldReturnNewAddressWithUpdatedCity()
    {
        // Arrange
        var original = new Address("100 Main St", "Springfield", "IL", "US", "62701");

        // Act
        var updated = original.WithCity("Chicago");

        // Assert
        updated.City.Should().Be("Chicago");
        original.City.Should().Be("Springfield");
    }

    [Fact]
    public void WithState_ShouldReturnNewAddressWithUpdatedState()
    {
        // Arrange
        var original = new Address("100 Main St", "Springfield", "IL", "US", "62701");

        // Act
        var updated = original.WithState("CA");

        // Assert
        updated.State.Should().Be("CA");
        original.State.Should().Be("IL");
    }

    [Fact]
    public void WithZipCode_ShouldReturnNewAddressWithUpdatedZipCode()
    {
        // Arrange
        var original = new Address("100 Main St", "Springfield", "IL", "US", "62701");

        // Act
        var updated = original.WithZipCode("90210");

        // Assert
        updated.ZipCode.Should().Be("90210");
        original.ZipCode.Should().Be("62701");
    }

    [Fact]
    public void WithCountry_ShouldReturnNewAddressWithUpdatedCountry()
    {
        // Arrange
        var original = new Address("100 Main St", "Springfield", "IL", "US", "62701");

        // Act
        var updated = original.WithCountry("CA");

        // Assert
        updated.Country.Should().Be("CA");
        original.Country.Should().Be("US");
    }

    // ========================================================================
    // ToString
    // ========================================================================

    [Fact]
    public void ToString_ShouldReturnFormattedAddress()
    {
        // Arrange
        var address = new Address("100 Main St", "Springfield", "IL", "US", "62701");

        // Act
        var str = address.ToString();

        // Assert
        str.Should().Contain("100 Main St");
        str.Should().Contain("Springfield");
        str.Should().Contain("IL");
        str.Should().Contain("62701");
    }
}
