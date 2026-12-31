namespace PetShoes.Stock.Domain.ValueObjects;

public sealed record Sku
{
    public const int MaximumLength = 64;

    public string Value { get; }

    public Sku(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("SKU cannot be empty.", nameof(value));
        }

        var normalizedValue = value.Trim().ToUpperInvariant();
        if (normalizedValue.Length > MaximumLength)
        {
            throw new ArgumentOutOfRangeException(nameof(value), $"SKU cannot exceed {MaximumLength} characters.");
        }

        if (normalizedValue.Any(character =>
                (character is < 'A' or > 'Z') &&
                (character is < '0' or > '9') &&
                character != '-'))
        {
            throw new ArgumentException("SKU can contain only letters, numbers, and hyphens.", nameof(value));
        }

        Value = normalizedValue;
    }

    public override string ToString() => Value;
}
