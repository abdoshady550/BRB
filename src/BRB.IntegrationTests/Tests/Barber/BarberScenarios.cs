using BRB.IntegrationTests.TestInfrastructure;
using BRB.Contracts.Responses;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;

namespace BRB.IntegrationTests.Tests.Barber;

[Collection("Integration")]
public class BarberScenarios : IntegrationTestBase, IClassFixture<CustomWebApplicationFactory>
{
    private static int _counter;

    public BarberScenarios(CustomWebApplicationFactory factory, ContainerFixture containers)
        : base(factory, containers) { }

    [Fact]
    public async Task SearchBarbers_ReturnsApprovedBarbers()
    {
        var barbers = await GetAsync<List<BarberSearchItemResponse>>(
            "/api/barbers/search?latitude=30.0444&longitude=31.2357");

        barbers.Should().NotBeNull();
        barbers.Should().Contain(b => b.ShopName == "Ahmed's Barber Shop");
    }

    [Fact]
    public async Task SearchBarbers_WithPagination_ReturnsRequestedPage()
    {
        var response = await Client.GetAsync(
            "/api/barbers/search?latitude=30.0444&longitude=31.2357&page=1&pageSize=5");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var barbers = await UnwrapAsync<List<BarberSearchItemResponse>>(response);
        barbers.Should().NotBeNull();
    }

    [Fact]
    public async Task GetBarberProfile_ById_ReturnsProfile()
    {
        var barbers = await GetAsync<List<BarberSearchItemResponse>>(
            "/api/barbers/search?latitude=30.0444&longitude=31.2357");
        barbers.Should().NotBeNullOrEmpty();

        var profile = await GetAsync<BarberProfileResponse>($"/api/barbers/{barbers![0].Id}");

        profile.Should().NotBeNull();
        profile!.ShopName.Should().Be("Ahmed's Barber Shop");
        profile.Services.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetBarberProfile_NotFound_Returns404()
    {
        var response = await Client.GetAsync($"/api/barbers/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateProfile_AsBarber_ReturnsProfileId()
    {
        var phone = $"010{10000000 + Interlocked.Increment(ref _counter):D8}";
        await PostAsync("/api/auth/register", new
        {
            fullName = "New Barber",
            phoneNumber = phone,
            role = "Barber",
        });
        await PostAsync("/api/auth/login", new { phoneNumber = phone });
        var verify = await PostAsync<VerifyOtpResponse>("/api/auth/verify-otp", new
        {
            phoneNumber = phone,
            otpCode = "999999",
        });
        SetAuthToken(verify!.AccessToken);

        var response = await PostAsync("/api/barbers/profile", new
        {
            shopName = "New Shop",
            bio = "A new barber shop",
            latitude = 30.05,
            longitude = 31.24,
            serviceAreaKm = 10.0,
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await UnwrapAsync<CreateBarberProfileResponse>(response);
        result.Should().NotBeNull();
        result!.BarberId.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetServices_ForBarber_ReturnsServiceList()
    {
        var barbers = await GetAsync<List<BarberSearchItemResponse>>(
            "/api/barbers/search?latitude=30.0444&longitude=31.2357");
        barbers.Should().NotBeNullOrEmpty();

        await LoginAsCustomerAsync();

        var services = await GetAsync<List<ServiceResponse>>($"/api/services/{barbers![0].Id}");

        services.Should().NotBeNull();
        services.Should().NotBeEmpty();
        services.Should().Contain(s => s.Name == "Haircut");
    }
}

public record CreateBarberProfileResponse(Guid BarberId);
