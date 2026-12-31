using PetShoes.Stock.Domain.ValueObjects;

namespace PetShoes.Stock.Tests.Domain;

public sealed class SkuTests
{
    [Theory]
    [InlineData(" pet-blue-38 ", "PET-BLUE-38")]
    [InlineData("sku-001", "SKU-001")]
    public void Constructor_trims_and_normalizes_case(string input, string expected)
    {
        var sku = new Sku(input);

        Assert.Equal(expected, sku.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_rejects_empty_value(string? input)
    {
        Assert.Throws<ArgumentException>(() => new Sku(input!));
    }

    [Fact]
    public void Constructor_rejects_unsupported_characters()
    {
        Assert.Throws<ArgumentException>(() => new Sku("PET BLUE 38"));
    }

    [Fact]
    public void Constructor_rejects_value_longer_than_maximum()
    {
        var value = new string('A', Sku.MaximumLength + 1);

        Assert.Throws<ArgumentOutOfRangeException>(() => new Sku(value));
    }
}
