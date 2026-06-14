using BRB.Application.Features.Wallet.GetBalance;
using BRB.Application.Features.Wallet.GetTransactions;
using BRB.Application.Features.Wallet.TopUp;
using BRB.Contracts.Requests;
using BRB.Contracts.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace BRB.Api.Controllers;

[Authorize(Policy = "BarberOnly")]
public sealed class WalletController : BaseController
{
    private readonly IMessageBus _bus;

    public WalletController(IMessageBus bus)
    {
        _bus = bus;
    }

    [HttpGet("balance")]
    public async Task<IActionResult> GetBalance(CancellationToken ct)
    {
        var query = new GetWalletBalanceQuery(GetUserId());
        var wallet = await _bus.InvokeAsync<WalletResponse?>(query, ct);

        if (wallet is null)
            return Fail("Wallet not found.", statusCode: 404);

        return Ok(wallet);
    }

    [HttpPost("top-up")]
    public async Task<IActionResult> TopUp([FromBody] TopUpWalletRequest request, CancellationToken ct)
    {
        var command = new TopUpWalletCommand(GetUserId(), request.Amount, request.PaymentMethod, request.IdempotencyKey);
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
        var query = new GetWalletTransactionsQuery(GetUserId(), page, pageSize);
        var transactions = await _bus.InvokeAsync<List<WalletTransactionResponse>>(query, ct);
        return Ok(transactions);
    }
}
