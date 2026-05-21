using ERP.Domain.Common;

namespace ERP.Domain.ValueObjects;

public class Address : ValueObject<Address>
{
    public string Street { get; private set; }
    public string City { get; private set; }
    public string State { get; private set; }
    public string Country { get; private set; }
    public string PostalCode { get; private set; }
    public string ZipCode => PostalCode;

    private Address()
    {
        Street = string.Empty;
        City = string.Empty;
        State = string.Empty;
        Country = string.Empty;
        PostalCode = string.Empty;
    }

    public Address(
        string street,
        string city,
        string state,
        string country,
        string postalCode)
    {
        var trimmedStreet = street?.Trim();
        var trimmedCity = city?.Trim();
        var trimmedState = state?.Trim();
        var trimmedCountry = country?.Trim();
        var trimmedPostalCode = postalCode?.Trim();

        if (string.IsNullOrEmpty(trimmedStreet))
            throw new ArgumentException("Street cannot be empty.", nameof(street));
        if (string.IsNullOrEmpty(trimmedCity))
            throw new ArgumentException("City cannot be empty.", nameof(city));
        if (string.IsNullOrEmpty(trimmedState))
            throw new ArgumentException("State cannot be empty.", nameof(state));
        if (string.IsNullOrEmpty(trimmedCountry))
            throw new ArgumentException("Country cannot be empty.", nameof(country));
        if (string.IsNullOrEmpty(trimmedPostalCode))
            throw new ArgumentException("Postal code cannot be empty.", nameof(postalCode));

        Street = trimmedStreet;
        City = trimmedCity;
        State = trimmedState;
        Country = trimmedCountry;
        PostalCode = trimmedPostalCode;
    }

    public static Address Empty => new("", "", "", "", "");

    public bool IsEmpty => string.IsNullOrWhiteSpace(Street);

    public Address WithStreet(string street) => new(street, City, State, Country, PostalCode);
    public Address WithCity(string city) => new(Street, city, State, Country, PostalCode);
    public Address WithState(string state) => new(Street, City, state, Country, PostalCode);
    public Address WithZipCode(string zipCode) => new(Street, City, State, Country, zipCode);
    public Address WithCountry(string country) => new(Street, City, State, country, PostalCode);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Street;
        yield return City;
        yield return State;
        yield return Country;
        yield return PostalCode;
    }

    public override string ToString() =>
        string.IsNullOrWhiteSpace(Street)
            ? "(Empty)"
            : $"{Street}, {City}, {State} {PostalCode}, {Country}";
}
