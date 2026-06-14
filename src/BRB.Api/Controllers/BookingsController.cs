using BRB.Application.Features.Bookings;
using BRB.Application.Features.Bookings.CancelBooking;
using BRB.Application.Features.Bookings.CompleteBooking;
using BRB.Application.Features.Bookings.ConfirmBooking;
using BRB.Application.Features.Bookings.CreateBooking;
using BRB.Application.Features.Bookings.GetBooking;
using BRB.Application.Features.Bookings.ListBookings;
using BRB.Contracts.Requests;
using BRB.Contracts.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace BRB.Api.Controllers;

[Authorize]
public sealed class BookingsController : BaseController
{
    private readonly IMessageBus _bus;

    public BookingsController(IMessageBus bus)
    {
        _bus = bus;
    }

    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingRequest request, CancellationToken ct)
    {
        var command = new CreateBookingCommand(
            GetUserId(),
            request.BarberId,
            request.ServiceId,
            request.ScheduledAt,
            request.Street,
            request.City,
            request.Building,
            request.Apartment,
            request.Area,
            request.Governorate,
            request.Landmark,
            request.IdempotencyKey);

        var result = await _bus.InvokeAsync<CreateBookingResult>(command, ct);

        if (!result.IsSuccess)
            return Fail(result.Error!, result.ErrorCode);

        return Ok(new { bookingId = result.BookingId });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetBooking(Guid id, CancellationToken ct)
    {
        var query = new GetBookingQuery(id);
        var booking = await _bus.InvokeAsync<BookingResponse?>(query, ct);

        if (booking is null)
            return Fail("Booking not found.", statusCode: 404);

        return Ok(booking);
    }

    [HttpGet]
    public async Task<IActionResult> ListBookings(
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = new ListBookingsQuery(UserId: GetUserId(), BarberId: null, Status: status, Page: page, PageSize: pageSize);
        var result = await _bus.InvokeAsync<PagedResponse<BookingResponse>>(query, ct);
        return Ok(result);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> CancelBooking(Guid id, [FromBody] CancelBookingRequest? request, CancellationToken ct)
    {
        var command = new CancelBookingCommand(id, GetUserId(), request?.Reason);
        var result = await _bus.InvokeAsync<BookingActionResult>(command, ct);

        if (!result.IsSuccess)
            return Fail(result.Error!, result.ErrorCode);

        return Ok(new { message = "Booking cancelled." });
    }

    [HttpPost("{id:guid}/confirm")]
    [Authorize(Policy = "BarberOnly")]
    public async Task<IActionResult> ConfirmBooking(Guid id, CancellationToken ct)
    {
        var command = new ConfirmBookingCommand(id, GetUserId(), true);
        var result = await _bus.InvokeAsync<BookingActionResult>(command, ct);

        if (!result.IsSuccess)
            return Fail(result.Error!, result.ErrorCode);

        return Ok(new { message = "Booking confirmed." });
    }

    [HttpPost("{id:guid}/reject")]
    [Authorize(Policy = "BarberOnly")]
    public async Task<IActionResult> RejectBooking(Guid id, [FromBody] RejectBookingRequest? request, CancellationToken ct)
    {
        var command = new ConfirmBookingCommand(id, GetUserId(), false);
        var result = await _bus.InvokeAsync<BookingActionResult>(command, ct);

        if (!result.IsSuccess)
            return Fail(result.Error!, result.ErrorCode);

        return Ok(new { message = "Booking rejected." });
    }

    [HttpPost("{id:guid}/complete")]
    [Authorize(Policy = "BarberOnly")]
    public async Task<IActionResult> CompleteBooking(Guid id, CancellationToken ct)
    {
        var command = new CompleteBookingCommand(id, GetUserId());
        var result = await _bus.InvokeAsync<BookingActionResult>(command, ct);

        if (!result.IsSuccess)
            return Fail(result.Error!, result.ErrorCode);

        return Ok(new { message = "Booking completed." });
    }
}
