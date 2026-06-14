using BRB.Infrastructure.Persistence;
using BRB.Contracts.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BRB.Api.Controllers;

[Authorize(Policy = "AdminOnly")]
public sealed class AdminController : BaseController
{
    private readonly AppDbContext _context;
    private readonly ILogger<AdminController> _logger;

    public AdminController(AppDbContext context, ILogger<AdminController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet("verification-queue")]
    public async Task<IActionResult> GetVerificationQueue(CancellationToken ct)
    {
        var pending = await _context.BarberProfiles
            .Where(b => b.VerificationStatus == Domain.Common.Enums.VerificationStatus.Pending)
            .Select(b => new
            {
                b.Id,
                b.ShopName,
                b.CreatedAtUtc,
            })
            .ToListAsync(ct);

        return Ok(pending);
    }

    [HttpPost("verify-barber/{barberId:guid}")]
    public async Task<IActionResult> VerifyBarber(Guid barberId, [FromBody] VerifyBarberRequest request, CancellationToken ct)
    {
        var barber = await _context.BarberProfiles
            .FirstOrDefaultAsync(b => b.Id == barberId, ct);

        if (barber is null)
            return Fail("Barber not found.", statusCode: 404);

        if (request.Approved)
            barber.Approve(GetUserId());
        else
            barber.Reject(GetUserId(), request.Notes);

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Barber {BarberId} verification {Status} by admin {AdminId}",
            barberId, request.Approved ? "approved" : "rejected", GetUserId());

        return Ok(new { message = $"Barber verification {request.Approved}." });
    }
}
