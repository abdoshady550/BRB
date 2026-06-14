using BRB.Infrastructure.Persistence;
using BRB.Contracts.Requests;
using BRB.Contracts.Responses;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BRB.Api.Controllers;

[Authorize]
public sealed class ServicesController : BaseController
{
    private readonly AppDbContext _context;

    public ServicesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    [Authorize(Policy = "BarberOnly")]
    public async Task<IActionResult> CreateService([FromBody] CreateServiceRequest request, CancellationToken ct)
    {
        var barber = await _context.BarberProfiles
            .FirstOrDefaultAsync(b => b.UserId == GetUserId(), ct);

        if (barber is null)
            return Fail("Barber profile not found.");

        var serviceType = request.Type.Equals("home_visit", StringComparison.OrdinalIgnoreCase)
            ? Domain.Common.Enums.ServiceType.HomeVisit
            : Domain.Common.Enums.ServiceType.InShop;

        var service = barber.AddService(request.Name, serviceType, request.Price, request.DurationMinutes);
        await _context.SaveChangesAsync(ct);

        return Ok(new { serviceId = service.Id });
    }

    [HttpGet("{barberId:guid}")]
    public async Task<IActionResult> GetServices(Guid barberId, CancellationToken ct)
    {
        var services = await _context.Services
            .Where(s => s.BarberProfileId == barberId && s.IsActive)
            .ProjectToType<ServiceResponse>()
            .ToListAsync(ct);

        return Ok(services);
    }
}
