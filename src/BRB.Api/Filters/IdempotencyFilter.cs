namespace BRB.Api.Filters;

public sealed class IdempotencyFilter : IEndpointFilter
{
    private static readonly Dictionary<string, IResult> _cache = new();
    private readonly ILogger<IdempotencyFilter> _logger;

    public IdempotencyFilter(ILogger<IdempotencyFilter> logger)
    {
        _logger = logger;
    }

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var idempotencyKey = context.HttpContext.Request.Headers["Idempotency-Key"].FirstOrDefault();

        if (string.IsNullOrEmpty(idempotencyKey))
            return await next(context);

        if (_cache.TryGetValue(idempotencyKey, out var cachedResult))
        {
            _logger.LogInformation("Returning cached response for idempotency key {Key}", idempotencyKey);
            return cachedResult;
        }

        var result = await next(context);

        if (result is IResult httpResult)
        {
            _cache[idempotencyKey] = httpResult;
            _ = CleanupKey(idempotencyKey, TimeSpan.FromHours(1));
        }

        return result;
    }

    private static async Task CleanupKey(string key, TimeSpan delay)
    {
        await Task.Delay(delay);
        _cache.Remove(key);
    }
}
