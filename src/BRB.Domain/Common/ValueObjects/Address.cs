using BRB.SharedKernel;

namespace BRB.Domain.Common.ValueObjects;

public class Address : ValueObject
{
    public string Street { get; }
    public string? Building { get; }
    public string? Apartment { get; }
    public string? Area { get; }
    public string City { get; }
    public string? Governorate { get; }
    public string? Landmark { get; }

    public Address(
        string street,
        string city,
        string? building = null,
        string? apartment = null,
        string? area = null,
        string? governorate = null,
        string? landmark = null)
    {
        Guard.AgainstEmptyString(street, nameof(street));
        Guard.AgainstEmptyString(city, nameof(city));
        Street = street;
        City = city;
        Building = building;
        Apartment = apartment;
        Area = area;
        Governorate = governorate;
        Landmark = landmark;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Street;
        yield return Building;
        yield return Apartment;
        yield return Area;
        yield return City;
        yield return Governorate;
        yield return Landmark;
    }
}
