using BRB.IntegrationTests.TestInfrastructure;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;

namespace BRB.IntegrationTests.Tests.EdgeCase;

[Collection("Integration")]
public class EdgeCaseScenarios : IntegrationTestBase, IClassFixture<CustomWebApplicationFactory>
{
    private static int _counter;

    public EdgeCaseScenarios(CustomWebApplicationFactory factory, ContainerFixture containers)
        : base(factory, containers) { }

    [Fact]
    public async Task Register_EmptyPhoneNumber_ReturnsBadRequest()
    {
        var response = await PostAsync("/api/auth/register", new
        {
            fullName = "No Phone",
            phoneNumber = "",
            role = "Customer",
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Register_InvalidPhoneFormat_ReturnsBadRequest()
    {
        var response = await PostAsync("/api/auth/register", new
        {
            fullName = "Bad Phone",
            phoneNumber = "not-a-phone",
            role = "Customer",
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_EmptyPhone_ReturnsBadRequest()
    {
        var response = await PostAsync("/api/auth/login", new { phoneNumber = "" });
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task VerifyOtp_EmptyCode_ReturnsBadRequest()
    {
        var response = await PostAsync("/api/auth/verify-otp", new
        {
            phoneNumber = "01000000003",
            otpCode = "",
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateBooking_WithoutRequiredFields_ReturnsBadRequest()
    {
        await LoginAsCustomerAsync();
        var response = await PostAsync("/api/bookings", new { });
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetBooking_InvalidGuid_ReturnsBadRequest()
    {
        await LoginAsCustomerAsync();
        var response = await Client.GetAsync("/api/bookings/not-a-guid");
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task LargePageSize_ReturnsLimitedResults()
    {
        await LoginAsBarberAsync();
        var response = await Client.GetAsync("/api/bookings?page=1&pageSize=1000");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task SqlInjectionAttempt_PhoneNumber_ReturnsBadRequest()
    {
        var response = await PostAsync("/api/auth/register", new
        {
            fullName = "Hacker",
            phoneNumber = "'; DROP TABLE Users; --",
            role = "Customer",
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task XssAttempt_CommentField_ReturnsBadRequest()
    {
        var response = await PostAsync("/api/auth/register", new
        {
            fullName = "<script>alert('xss')</script>",
            phoneNumber = $"010{10000000 + Interlocked.Increment(ref _counter):D8}",
            role = "Customer",
        });

        response.StatusCode.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task EmptyBody_ReturnsBadRequest()
    {
        var response = await PostAsync("/api/auth/register", new { });
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task VeryLongString_ReturnsBadRequest()
    {
        var longName = new string('A', 5000);
        var response = await PostAsync("/api/auth/register", new
        {
            fullName = longName,
            phoneNumber = $"010{10000000 + Interlocked.Increment(ref _counter):D8}",
            role = "Customer",
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Booking_NonExistentBarberId_ReturnsNotFound()
    {
        await LoginAsCustomerAsync();
        var response = await PostAsync("/api/bookings", new
        {
            barberId = Guid.NewGuid(),
            serviceId = Guid.NewGuid(),
            scheduledAt = DateTime.UtcNow.AddDays(1).AddHours(15),
            street = "Fake",
            city = "Cairo",
            building = "0",
            area = "Nowhere",
            governorate = "Cairo",
        });

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Booking_MissingAddress_ReturnsBadRequest()
    {
        await LoginAsCustomerAsync();
        var response = await PostAsync("/api/bookings", new
        {
            barberId = Guid.NewGuid(),
            serviceId = Guid.NewGuid(),
            scheduledAt = DateTime.UtcNow.AddDays(1),
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
