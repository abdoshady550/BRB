namespace BRB.Contracts.Requests;

public sealed record SetCommissionRateRequest(
    string AcquisitionSource,
    decimal RatePercentage);
