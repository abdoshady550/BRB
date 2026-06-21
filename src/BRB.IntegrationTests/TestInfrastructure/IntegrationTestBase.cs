using BRB.Contracts.Responses;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BRB.IntegrationTests.TestInfrastructure;

[Collection("Integration")]
public abstract class IntegrationTestBase
{
    protected readonly HttpClient Client;
    protected readonly CustomWebApplicationFactory Factory;
    protected readonly ContainerFixture Containers;

    protected static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    protected IntegrationTestBase(CustomWebApplicationFactory factory, ContainerFixture containers)
    {
        Factory = factory;
        Containers = containers;
        Client = factory.CreateClient();
        Client.Timeout = TimeSpan.FromSeconds(30);
    }

    protected async Task LoginAsAsync(string phoneNumber)
    {
        var loginResp = await Client.PostAsJsonAsync("/api/auth/login", new { phoneNumber });
        loginResp.EnsureSuccessStatusCode();

        var verifyResp = await Client.PostAsJsonAsync("/api/auth/verify-otp", new
        {
            phoneNumber,
            otpCode = "999999",
        });
        verifyResp.EnsureSuccessStatusCode();
        var envelope = await verifyResp.Content.ReadFromJsonAsync<ApiResponse<VerifyOtpResponse>>(JsonOptions);
        var content = envelope?.Data;

        if (content?.AccessToken is not null)
        {
            Client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", content.AccessToken);
        }
    }

    protected async Task LoginAsAdminAsync() => await LoginAsAsync("01000000001");
    protected async Task LoginAsBarberAsync() => await LoginAsAsync("01000000002");
    protected async Task LoginAsCustomerAsync() => await LoginAsAsync("01000000003");

    protected void SetAuthToken(string token)
    {
        Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    protected void ClearAuth()
    {
        Client.DefaultRequestHeaders.Authorization = null;
    }

    protected async Task<T?> GetAsync<T>(string url)
    {
        var response = await Client.GetAsync(url);
        response.EnsureSuccessStatusCode();
        var envelope = await response.Content.ReadFromJsonAsync<ApiResponse<T>>(JsonOptions);
        return envelope is not null ? envelope.Data : default;
    }

    protected async Task<HttpResponseMessage> PostAsync(string url, object body)
    {
        return await Client.PostAsJsonAsync(url, body, JsonOptions);
    }

    protected async Task<TResponse?> PostAsync<TResponse>(string url, object body)
    {
        var response = await Client.PostAsJsonAsync(url, body, JsonOptions);
        response.EnsureSuccessStatusCode();
        var envelope = await response.Content.ReadFromJsonAsync<ApiResponse<TResponse>>(JsonOptions);
        return envelope is not null ? envelope.Data : default;
    }

    protected async Task<HttpResponseMessage> PutAsync(string url, object body)
    {
        return await Client.PutAsJsonAsync(url, body, JsonOptions);
    }

    protected async Task<HttpResponseMessage> PatchAsync(string url, object body)
    {
        return await Client.PatchAsJsonAsync(url, body, JsonOptions);
    }

    protected async Task<T?> UnwrapAsync<T>(HttpResponseMessage response)
    {
        var envelope = await response.Content.ReadFromJsonAsync<ApiResponse<T>>(JsonOptions);
        return envelope is not null ? envelope.Data : default;
    }
}

public record VerifyOtpResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    string UserId,
    string Role);

public record AuthMessageResponse(string Message, string? UserId = null, DateTime? ExpiresAt = null);

[CollectionDefinition("Integration")]
public class IntegrationTestCollection : ICollectionFixture<ContainerFixture>
{
}
