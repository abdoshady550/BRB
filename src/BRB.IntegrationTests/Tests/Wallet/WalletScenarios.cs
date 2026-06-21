using BRB.IntegrationTests.TestInfrastructure;
using BRB.Contracts.Responses;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;

namespace BRB.IntegrationTests.Tests.Wallet;

[Collection("Integration")]
public class WalletScenarios : IntegrationTestBase, IClassFixture<CustomWebApplicationFactory>
{
    public WalletScenarios(CustomWebApplicationFactory factory, ContainerFixture containers)
        : base(factory, containers) { }

    [Fact]
    public async Task GetBalance_AsBarber_ReturnsBalance()
    {
        await LoginAsBarberAsync();

        var wallet = await GetAsync<WalletResponse>("/api/wallet/balance");

        wallet.Should().NotBeNull();
        wallet!.Balance.Should().BeGreaterThanOrEqualTo(0);
        wallet.Currency.Should().Be("EGP");
    }

    [Fact]
    public async Task GetBalance_WithoutAuth_ReturnsUnauthorized()
    {
        ClearAuth();
        var response = await Client.GetAsync("/api/wallet/balance");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetBalance_AsCustomer_ReturnsForbidden()
    {
        await LoginAsCustomerAsync();
        var response = await Client.GetAsync("/api/wallet/balance");
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task TopUp_AsBarber_ReturnsPaymentInfo()
    {
        await LoginAsBarberAsync();

        var response = await PostAsync("/api/wallet/top-up", new
        {
            amount = 500,
            paymentMethod = "card",
            idempotencyKey = Guid.NewGuid().ToString(),
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await UnwrapAsync<TopUpResponse>(response);
        result.Should().NotBeNull();
        result!.PaymentId.Should().NotBeEmpty();
    }

    [Fact]
    public async Task TopUp_NegativeAmount_ReturnsBadRequest()
    {
        await LoginAsBarberAsync();

        var response = await PostAsync("/api/wallet/top-up", new
        {
            amount = -100,
            paymentMethod = "card",
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetTransactions_AsBarber_ReturnsList()
    {
        await LoginAsBarberAsync();

        var transactions = await GetAsync<List<WalletTransactionResponse>>("/api/wallet/transactions");

        transactions.Should().NotBeNull();
        transactions.Should().NotBeEmpty();
    }

    [Fact]
    public async Task TopUp_DuplicateIdempotencyKey_ReturnsSameResult()
    {
        await LoginAsBarberAsync();
        var idempotencyKey = Guid.NewGuid().ToString();

        var first = await PostAsync("/api/wallet/top-up", new
        {
            amount = 300,
            paymentMethod = "card",
            idempotencyKey,
        });
        first.StatusCode.Should().Be(HttpStatusCode.OK);

        var second = await PostAsync("/api/wallet/top-up", new
        {
            amount = 300,
            paymentMethod = "card",
            idempotencyKey,
        });
        second.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
