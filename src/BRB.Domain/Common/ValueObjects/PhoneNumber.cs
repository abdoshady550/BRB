using BRB.SharedKernel;

namespace BRB.Domain.Common.ValueObjects;

public class PhoneNumber : ValueObject
{
    public string CountryCode { get; }
    public string Number { get; }

    private PhoneNumber(string countryCode, string number)
    {
        Guard.AgainstEmptyString(countryCode, nameof(countryCode));
        Guard.AgainstEmptyString(number, nameof(number));
        CountryCode = countryCode;
        Number = number;
    }

    public static PhoneNumber Egypt(string number)
    {
        if (!number.StartsWith("01") || number.Length != 11)
            throw new ArgumentException("Invalid Egyptian phone number format.", nameof(number));
        return new PhoneNumber("+20", number);
    }

    public string FullNumber => $"{CountryCode}{Number}";

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return CountryCode;
        yield return Number;
    }

    public override string ToString() => FullNumber;
}
