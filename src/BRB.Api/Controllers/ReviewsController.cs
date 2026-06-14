using BRB.Application.Features.Reviews.CreateReview;
using BRB.Contracts.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace BRB.Api.Controllers;

[Authorize]
public sealed class ReviewsController : BaseController
{
    private readonly IMessageBus _bus;

    public ReviewsController(IMessageBus bus)
    {
        _bus = bus;
    }

    [HttpPost]
    public async Task<IActionResult> CreateReview([FromBody] CreateReviewRequest request, CancellationToken ct)
    {
        var command = new CreateReviewCommand(
            request.BookingId,
            GetUserId(),
            request.BarberId,
            request.Rating,
            request.Comment);

        var result = await _bus.InvokeAsync<ReviewResult>(command, ct);

        if (!result.IsSuccess)
            return Fail(result.Error!);

        return Ok(new { reviewId = result.ReviewId });
    }
}
