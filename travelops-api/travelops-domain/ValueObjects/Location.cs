namespace TravelOps.Domain.ValueObjects;

public class Location : ValueObject
{
    public string City { get; private set; }
    public string State { get; private set; }
    public string Country { get; private set; }
    public string? Address { get; private set; }

    private Location() { }

    private Location(string city, string state, string country, string? address = null)
    {
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City cannot be null or empty", nameof(city));

        if (string.IsNullOrWhiteSpace(state))
            throw new ArgumentException("State cannot be null or empty", nameof(state));

        if (string.IsNullOrWhiteSpace(country))
            throw new ArgumentException("Country cannot be null or empty", nameof(country));

        City = city;
        State = state;
        Country = country.ToUpperInvariant();
        Address = address;
    }

    public static Location Create(string city, string state, string country, string? address = null)
    {
        return new Location(city, state, country, address);
    }
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return City;
        yield return State;
        yield return Country;
        yield return Address ?? string.Empty;
    }

}