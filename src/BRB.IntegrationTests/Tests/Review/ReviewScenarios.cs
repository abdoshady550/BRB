using BRB.IntegrationTests.TestInfrastructure;
using BRB.Contracts.Responses;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;

namespace BRB.IntegrationTests.Tests.Review;

[Collection("Integration")]
public class ReviewScenarios : IntegrationTestBase, IClassFixture<CustomWebApplicationFactory>
{
    public ReviewScenarios(CustomWebApplicationFactory factory, ContainerFixture containers)
        : base(factory, containers) { }

    private async Task<BarberProfileResponse> GetFirstBarberAsync()
    {
        var barbers = await GetAsync<List<BarberSearchItemResponse>>(
            "/api/barbers/search?latitude=30.0444&longitude=31.2357");
        return (await GetAsync<BarberProfileResponse>($"/api/barbers/{barbers![0].Id}"))!;
    }

    private async Task<Guid> CreateAndCompleteBookingAsync()
    {
        await LoginAsCustomerAsync();
        var barber = await GetFirstBarberAsync();
        var service = barber.Services.First();
        var scheduledAt = DateTime.UtcNow.AddDays(3).AddHours(10);

        var booking = await PostAsync<CreateBookingResponse>("/api/bookings", new
        {
            barberId = barber.Id,
            serviceId = service.Id,
            scheduledAt,
            street = "Review Test",
            city = "Cairo",
            building = "15",
            area = "Dokki",
            governorate = "Cairo",
        });

        await LoginAsBarberAsync();
        await PostAsync($"/api/bookings/{booking!.BookingId}/confirm", new { });
        await PostAsync($"/api/bookings/{booking.BookingId}/complete", new { });

        return booking.BookingId;
    }

    [Fact]
    public async Task CreateReview_ForCompletedBooking_ReturnsReviewId()
    {
        var bookingId = await CreateAndCompleteBookingAsync();
        var barbers = await GetAsync<List<BarberSearchItemResponse>>(
            "/api/barbers/search?latitude=30.0444&longitude=31.2357");

        await LoginAsCustomerAsync();
        var response = await PostAsync("/api/reviews", new
        {
            bookingId,
            barberId = barbers![0].Id,
            rating = 5,
            comment = "Excellent service!",
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await UnwrapAsync<CreateReviewResponse>(response);
        result.Should().NotBeNull();
        result!.ReviewId.Should().NotBeEmpty();
    }

    [Fact]
    public async Task CreateReview_InvalidRating_ReturnsBadRequest()
    {
        var bookingId = await CreateAndCompleteBookingAsync();
        var barbers = await GetAsync<List<BarberSearchItemResponse>>(
            "/api/barbers/search?latitude=30.0444&longitude=31.2357");

        await LoginAsCustomerAsync();
        var response = await PostAsync("/api/reviews", new
        {
            bookingId,
            barberId = barbers![0].Id,
            rating = 6,
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateReview_Duplicate_ReturnsConflict()
    {
        var bookingId = await CreateAndCompleteBookingAsync();
        var barbers = await GetAsync<List<BarberSearchItemResponse>>(
            "/api/barbers/search?latitude=30.0444&longitude=31.2357");

        await LoginAsCustomerAsync();
        var first = await PostAsync("/api/reviews", new
        {
            bookingId,
            barberId = barbers![0].Id,
            rating = 4,
            comment = "Good",
        });
        first.StatusCode.Should().Be(HttpStatusCode.OK);

        var second = await PostAsync("/api/reviews", new
        {
            bookingId,
            barberId = barbers![0].Id,
            rating = 4,
            comment = "Good",
        });
        second.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }
}

public record CreateReviewResponse(Guid ReviewId);
