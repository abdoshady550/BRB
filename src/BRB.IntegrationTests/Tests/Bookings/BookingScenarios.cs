using BRB.IntegrationTests.TestInfrastructure;
using BRB.Contracts.Responses;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;

namespace BRB.IntegrationTests.Tests.Bookings;

[Collection("Integration")]
public class BookingScenarios : IntegrationTestBase, IClassFixture<CustomWebApplicationFactory>
{
    public BookingScenarios(CustomWebApplicationFactory factory, ContainerFixture containers)
        : base(factory, containers) { }

    private async Task<BarberProfileResponse> GetFirstBarberAsync()
    {
        var barbers = await GetAsync<List<BarberSearchItemResponse>>(
            "/api/barbers/search?latitude=30.0444&longitude=31.2357");
        barbers.Should().NotBeNullOrEmpty();

        return (await GetAsync<BarberProfileResponse>($"/api/barbers/{barbers![0].Id}"))!;
    }

    [Fact]
    public async Task CreateBooking_WithValidData_ReturnsBookingId()
    {
        await LoginAsCustomerAsync();
        var barber = await GetFirstBarberAsync();
        var service = barber.Services.First(s => s.IsActive);
        var scheduledAt = DateTime.UtcNow.AddDays(1).AddHours(10);

        var response = await PostAsync("/api/bookings", new
        {
            barberId = barber.Id,
            serviceId = service.Id,
            scheduledAt,
            street = "Test Street",
            city = "Cairo",
            building = "12",
            apartment = "5",
            area = "Maadi",
            governorate = "Cairo",
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await UnwrapAsync<CreateBookingResponse>(response);
        result.Should().NotBeNull();
        result!.BookingId.Should().NotBeEmpty();
    }

    [Fact]
    public async Task CreateBooking_WithValidDataAndAddress_ReturnsBookingId()
    {
        await LoginAsCustomerAsync();
        var barber = await GetFirstBarberAsync();
        var service = barber.Services.First(s => s.IsActive);
        var scheduledAt = DateTime.UtcNow.AddDays(2).AddHours(14);

        var response = await PostAsync("/api/bookings", new
        {
            barberId = barber.Id,
            serviceId = service.Id,
            scheduledAt,
            street = "Main St",
            city = "Alexandria",
            building = "42",
            apartment = "3A",
            area = "Semouha",
            governorate = "Alexandria",
            landmark = "Near the mall",
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CreateBooking_WithoutAuth_ReturnsUnauthorized()
    {
        ClearAuth();
        var response = await PostAsync("/api/bookings", new
        {
            barberId = Guid.NewGuid(),
            serviceId = Guid.NewGuid(),
            scheduledAt = DateTime.UtcNow.AddDays(1),
            city = "Cairo",
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetBooking_ById_ReturnsBooking()
    {
        await LoginAsCustomerAsync();
        var barber = await GetFirstBarberAsync();
        var service = barber.Services.First(s => s.IsActive);
        var scheduledAt = DateTime.UtcNow.AddDays(1).AddHours(16);

        var createResult = await PostAsync<CreateBookingResponse>("/api/bookings", new
        {
            barberId = barber.Id,
            serviceId = service.Id,
            scheduledAt,
            street = "Get Test",
            city = "Cairo",
            building = "7",
            area = "Zamalek",
            governorate = "Cairo",
        });

        var booking = await GetAsync<BookingResponse>($"/api/bookings/{createResult!.BookingId}");
        booking.Should().NotBeNull();
        booking!.Id.Should().Be(createResult.BookingId);
        booking.Status.Should().Be("Pending");
        booking.CustomerId.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetBooking_NotFound_Returns404()
    {
        await LoginAsCustomerAsync();
        var response = await Client.GetAsync($"/api/bookings/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CancelBooking_ByCustomer_ReturnsSuccess()
    {
        await LoginAsCustomerAsync();
        var barber = await GetFirstBarberAsync();
        var service = barber.Services.First();
        var scheduledAt = DateTime.UtcNow.AddDays(1).AddHours(18);

        var createResult = await PostAsync<CreateBookingResponse>("/api/bookings", new
        {
            barberId = barber.Id,
            serviceId = service.Id,
            scheduledAt,
            street = "Cancel Test",
            city = "Cairo",
            building = "1",
            area = "Heliopolis",
            governorate = "Cairo",
        });

        var response = await PostAsync($"/api/bookings/{createResult!.BookingId}/cancel", new { });
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ConfirmBooking_ByBarber_ReturnsSuccess()
    {
        await LoginAsCustomerAsync();
        var barber = await GetFirstBarberAsync();
        var service = barber.Services.First();
        var scheduledAt = DateTime.UtcNow.AddDays(1).AddHours(9);

        var createResult = await PostAsync<CreateBookingResponse>("/api/bookings", new
        {
            barberId = barber.Id,
            serviceId = service.Id,
            scheduledAt,
            street = "Confirm Test",
            city = "Cairo",
            building = "3",
            area = "Nasr City",
            governorate = "Cairo",
        });

        await LoginAsBarberAsync();
        var response = await PostAsync($"/api/bookings/{createResult!.BookingId}/confirm", new { });
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CompleteBooking_FullFlow_ReturnsSuccess()
    {
        await LoginAsCustomerAsync();
        var barber = await GetFirstBarberAsync();
        var service = barber.Services.First();
        var scheduledAt = DateTime.UtcNow.AddDays(1).AddHours(11);

        var createResult = await PostAsync<CreateBookingResponse>("/api/bookings", new
        {
            barberId = barber.Id,
            serviceId = service.Id,
            scheduledAt,
            street = "Complete Flow",
            city = "Cairo",
            building = "9",
            area = "6 October",
            governorate = "Cairo",
        });
        var bookingId = createResult!.BookingId;

        await LoginAsBarberAsync();
        var confirmResp = await PostAsync($"/api/bookings/{bookingId}/confirm", new { });
        confirmResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var completeResp = await PostAsync($"/api/bookings/{bookingId}/complete", new { });
        completeResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CompleteBooking_CustomerRole_ReturnsForbidden()
    {
        await LoginAsCustomerAsync();
        var barber = await GetFirstBarberAsync();
        var service = barber.Services.First();
        var scheduledAt = DateTime.UtcNow.AddDays(1).AddHours(13);

        var createResult = await PostAsync<CreateBookingResponse>("/api/bookings", new
        {
            barberId = barber.Id,
            serviceId = service.Id,
            scheduledAt,
            street = "Forbidden",
            city = "Cairo",
            building = "5",
            area = "Mohandeseen",
            governorate = "Cairo",
        });

        var response = await PostAsync($"/api/bookings/{createResult!.BookingId}/complete", new { });
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task ListBookings_ReturnsPagedResults()
    {
        await LoginAsBarberAsync();
        var response = await Client.GetAsync("/api/bookings?page=1&pageSize=10");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await UnwrapAsync<PagedResponse<BookingResponse>>(response);
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateBooking_PastDate_ReturnsBadRequest()
    {
        await LoginAsCustomerAsync();
        var barber = await GetFirstBarberAsync();
        var service = barber.Services.First();

        var response = await PostAsync("/api/bookings", new
        {
            barberId = barber.Id,
            serviceId = service.Id,
            scheduledAt = DateTime.UtcNow.AddHours(-1),
            street = "Past",
            city = "Cairo",
            building = "0",
            area = "Downtown",
            governorate = "Cairo",
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}


