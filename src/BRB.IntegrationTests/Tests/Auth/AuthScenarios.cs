using BRB.IntegrationTests.TestInfrastructure;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;

namespace BRB.IntegrationTests.Tests.Auth;

[Collection("Integration")]
public class AuthScenarios : IntegrationTestBase, IClassFixture<CustomWebApplicationFactory>
{
    private static int _counter;

    public AuthScenarios(CustomWebApplicationFactory factory, ContainerFixture containers)
        : base(factory, containers) { }

    [Fact]
    public async Task Register_WithValidData_ReturnsCreated()
    {
        var phone = $"010{10000000 + Interlocked.Increment(ref _counter):D8}";
        var response = await PostAsync("/api/auth/register", new
        {
            fullName = "Test User",
            phoneNumber = phone,
            role = "Customer",
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await UnwrapAsync<AuthMessageResponse>(response);
        result.Should().NotBeNull();
        result!.UserId.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Register_DuplicatePhone_ReturnsConflict()
    {
        var response = await PostAsync("/api/auth/register", new
        {
            fullName = "Duplicate",
            phoneNumber = "01000000003",
            role = "Customer",
        });

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Register_InvalidRole_ReturnsBadRequest()
    {
        var response = await PostAsync("/api/auth/register", new
        {
            fullName = "Bad Role",
            phoneNumber = $"0100001{Interlocked.Increment(ref _counter):D7}",
            role = "SuperAdmin",
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_WithExistingPhone_ReturnsOtpMessage()
    {
        var response = await PostAsync("/api/auth/login", new
        {
            phoneNumber = "01000000003",
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await UnwrapAsync<AuthMessageResponse>(response);
        result.Should().NotBeNull();
        result!.Message.Should().NotBeNullOrEmpty();
        result.ExpiresAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Login_NonExistentUser_ReturnsNotFound()
    {
        var response = await PostAsync("/api/auth/login", new
        {
            phoneNumber = "01999999999",
        });

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task VerifyOtp_WithValidCode_ReturnsTokens()
    {
        await PostAsync("/api/auth/login", new { phoneNumber = "01000000003" });

        var response = await PostAsync("/api/auth/verify-otp", new
        {
            phoneNumber = "01000000003",
            otpCode = "999999",
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await UnwrapAsync<VerifyOtpResponse>(response);
        result.Should().NotBeNull();
        result!.AccessToken.Should().NotBeNullOrEmpty();
        result.RefreshToken.Should().NotBeNullOrEmpty();
        result.Role.Should().Be("Customer");
        result.UserId.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task VerifyOtp_InvalidCode_ReturnsUnauthorized()
    {
        var response = await PostAsync("/api/auth/verify-otp", new
        {
            phoneNumber = "01000000003",
            otpCode = "000000",
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task FullAuthFlow_RegisterLoginVerify_ReturnsValidToken()
    {
        var phone = $"010{10000000 + Interlocked.Increment(ref _counter):D8}";
        var registerResp = await PostAsync("/api/auth/register", new
        {
            fullName = "Full Flow",
            phoneNumber = phone,
            role = "Customer",
        });
        registerResp.StatusCode.Should().Be(HttpStatusCode.Created);

        var loginResp = await PostAsync("/api/auth/login", new { phoneNumber = phone });
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var verifyResp = await PostAsync("/api/auth/verify-otp", new
        {
            phoneNumber = phone,
            otpCode = "999999",
        });
        verifyResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var tokens = await UnwrapAsync<VerifyOtpResponse>(verifyResp);
        tokens.Should().NotBeNull();
        tokens!.AccessToken.Should().NotBeNullOrEmpty();

        SetAuthToken(tokens.AccessToken);
        var balanceResp = await Client.GetAsync("/api/bookings");
        balanceResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task RefreshToken_WithValidToken_ReturnsNewTokens()
    {
        await PostAsync("/api/auth/login", new { phoneNumber = "01000000003" });
        var verifyResp = await PostAsync<VerifyOtpResponse>("/api/auth/verify-otp", new
        {
            phoneNumber = "01000000003",
            otpCode = "999999",
        });
        verifyResp.Should().NotBeNull();

        var response = await PostAsync("/api/auth/refresh-token", new
        {
            accessToken = verifyResp!.AccessToken,
            refreshToken = verifyResp.RefreshToken,
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await UnwrapAsync<RefreshTokenResponse>(response);
        result.Should().NotBeNull();
        result!.AccessToken.Should().NotBeNullOrEmpty();
        result.RefreshToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task RefreshToken_InvalidToken_ReturnsUnauthorized()
    {
        var response = await PostAsync("/api/auth/refresh-token", new
        {
            accessToken = "invalid",
            refreshToken = "invalid",
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task SecuredEndpoint_NoAuth_ReturnsUnauthorized()
    {
        ClearAuth();
        var response = await Client.GetAsync("/api/bookings");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task SecuredEndpoint_InvalidToken_ReturnsUnauthorized()
    {
        SetAuthToken("invalid.jwt.token");
        var response = await Client.GetAsync("/api/bookings");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task LoginAsAdmin_CanAccessAdminEndpoints()
    {
        await LoginAsAdminAsync();
        var response = await Client.GetAsync("/api/admin/verification-queue");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task RoleBasedAccess_CustomerCannotAccessBarberWallet()
    {
        await LoginAsCustomerAsync();
        var response = await Client.GetAsync("/api/wallet/balance");
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task RoleBasedAccess_BarberCannotAccessAdminEndpoints()
    {
        await LoginAsBarberAsync();
        var response = await Client.GetAsync("/api/admin/verification-queue");
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

public record RefreshTokenResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt);
