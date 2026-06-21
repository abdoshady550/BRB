using BRB.Application.Features.Wallet.GetBalance;
using BRB.Application.Features.Wallet.GetTransactions;
using BRB.Application.Features.Wallet.TopUp;
using BRB.Contracts.Requests;
using BRB.Contracts.Responses;
using BRB.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wolverine;

namespace BRB.Api.Controllers;

[Authorize(Policy = "BarberOnly")]
public sealed class WalletController : BaseController
{
    private readonly IMessageBus _bus;
    private readonly AppDbContext _context;

    public WalletController(IMessageBus bus, AppDbContext context)
    {
        _bus = bus;
        _context = context;
    }

    private async Task<Guid?> GetBarberProfileIdAsync(CancellationToken ct)
    {
        var barberId = await _context.BarberProfiles
            .Where(b => b.UserId == _context.Users
                .Where(u => _context.Set<BRB.Infrastructure.Identity.ApplicationUser>()
                    .Any(iu => iu.Id == GetUserId() && iu.DomainUserId == u.Id))
                .Select(u => u.Id)
                .FirstOrDefault())
            .Select(b => (Guid?)b.Id)
            .FirstOrDefaultAsync(ct);
        return barberId;
    }

    [HttpGet("balance")]
    public async Task<IActionResult> GetBalance(CancellationToken ct)
    {
        var barberId = await GetBarberProfileIdAsync(ct);
        if (barberId is null)
            return Fail("Barber profile not found.", statusCode: 404);

        var query = new GetWalletBalanceQuery(barberId.Value);
        var wallet = await _bus.InvokeAsync<WalletResponse?>(query, ct);

        if (wallet is null)
            return Fail("Wallet not found.", statusCode: 404);

        return Ok(wallet);
    }

    [HttpPost("top-up")]
    public async Task<IActionResult> TopUp([FromBody] TopUpWalletRequest request, CancellationToken ct)
    {
        var barberId = await GetBarberProfileIdAsync(ct);
        if (barberId is null)
            return Fail("Barber profile not found.", statusCode: 404);

        var command = new TopUpWalletCommand(barberId.Value, request.Amount, request.PaymentMethod, request.IdempotencyKey);
        var result = await _bus.InvokeAsync<TopUpResult>(command, ct);

        if (!result.IsSuccess)
            return Fail(result.Error!);

        return Ok(new { paymentId = result.PaymentId, paymentUrl = result.PaymentUrl });
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var barberId = await GetBarberProfileIdAsync(ct);
        if (barberId is null)
            return Fail("Barber profile not found.", statusCode: 404);

        var query = new GetWalletTransactionsQuery(barberId.Value, page, pageSize);
        var transactions = await _bus.InvokeAsync<List<WalletTransactionResponse>>(query, ct);
        return Ok(transactions);
    }
}
