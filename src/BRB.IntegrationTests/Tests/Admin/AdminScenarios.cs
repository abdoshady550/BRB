using BRB.IntegrationTests.TestInfrastructure;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;

namespace BRB.IntegrationTests.Tests.Admin;

[Collection("Integration")]
public class AdminScenarios : IntegrationTestBase, IClassFixture<CustomWebApplicationFactory>
{
    private static int _counter;

    public AdminScenarios(CustomWebApplicationFactory factory, ContainerFixture containers)
        : base(factory, containers) { }

    [Fact]
    public async Task GetVerificationQueue_AsAdmin_ReturnsPendingBarbers()
    {
        await LoginAsAdminAsync();

        var response = await Client.GetAsync("/api/admin/verification-queue");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetVerificationQueue_WithoutAuth_ReturnsUnauthorized()
    {
        ClearAuth();
        var response = await Client.GetAsync("/api/admin/verification-queue");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetVerificationQueue_AsCustomer_ReturnsForbidden()
    {
        await LoginAsCustomerAsync();
        var response = await Client.GetAsync("/api/admin/verification-queue");
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task VerifyBarber_AsAdmin_ReturnsSuccess()
    {
        var phone = $"010{10000000 + Interlocked.Increment(ref _counter):D8}";
        await PostAsync("/api/auth/register", new
        {
            fullName = "Unverified Barber",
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

        var profileResp = await PostAsync("/api/barbers/profile", new
        {
            shopName = "Unverified Shop",
            bio = "Pending verification",
            latitude = 30.0,
            longitude = 31.0,
            serviceAreaKm = 5.0,
        });
        var profile = await UnwrapAsync<CreateBarberProfileResponse>(profileResp);

        await LoginAsAdminAsync();
        var response = await PostAsync($"/api/admin/verify-barber/{profile!.BarberId}", new
        {
            approved = true,
            notes = "Verified by admin",
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task VerifyBarber_NonExistent_ReturnsNotFound()
    {
        await LoginAsAdminAsync();
        var response = await PostAsync($"/api/admin/verify-barber/{Guid.NewGuid()}", new
        {
            approved = true,
        });

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
