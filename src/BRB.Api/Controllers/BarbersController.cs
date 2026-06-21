using BRB.Infrastructure.Persistence;
using BRB.Contracts.Requests;
using BRB.Contracts.Responses;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BRB.Api.Controllers;

[Authorize]
public sealed class BarbersController : BaseController
{
    private readonly AppDbContext _context;

    public BarbersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("search")]
    [AllowAnonymous]
    public async Task<IActionResult> Search(
        [FromQuery] double latitude,
        [FromQuery] double longitude,
        [FromQuery] double radiusKm = 10,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var barbers = await _context.BarberProfiles
            .Where(b => b.VerificationStatus == Domain.Common.Enums.VerificationStatus.Approved)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new BarberSearchItemResponse(
                b.Id,
                b.ShopName,
                b.Location != null ? b.Location.Latitude : 0,
                b.Location != null ? b.Location.Longitude : 0,
                0,
                b.RatingAverage,
                b.RatingCount,
                b.Services.Any() ? b.Services.Min(s => s.Price) : 0m,
                true))
            .ToListAsync(ct);

        return Ok(barbers);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProfile(Guid id, CancellationToken ct)
    {
        var barber = await _context.BarberProfiles
            .Include(b => b.Services.Where(s => s.IsActive))
            .FirstOrDefaultAsync(b => b.Id == id, ct);

        if (barber is null)
            return Fail("Barber not found.", statusCode: 404);

        var response = barber.Adapt<BarberProfileResponse>();
        return Ok(response);
    }

    [HttpPost("profile")]
    [Authorize(Policy = "BarberOnly")]
    public async Task<IActionResult> CreateProfile([FromBody] CreateBarberProfileRequest request, CancellationToken ct)
    {
        var existing = await _context.BarberProfiles
            .AnyAsync(b => b.UserId == GetUserId(), ct);

        if (existing)
            return Fail("Profile already exists.");

        var barber = new Domain.Aggregates.Barber.BarberProfile(
            GetUserId(), request.ShopName);

        if (request.Latitude.HasValue && request.Longitude.HasValue)
        {
            barber.UpdateDetails(
                request.ShopName, request.Bio,
                new Domain.Common.ValueObjects.Location(request.Latitude.Value, request.Longitude.Value),
                request.ServiceAreaKm);
        }

        _context.BarberProfiles.Add(barber);

        var wallet = new Domain.Aggregates.Wallet.Wallet(barber.Id);
        _context.Wallets.Add(wallet);

        await _context.SaveChangesAsync(ct);

        return Ok(new { barberId = barber.Id });
    }
}
