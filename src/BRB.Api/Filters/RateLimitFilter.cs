using System.Collections.Concurrent;

namespace BRB.Api.Filters;

public sealed class RateLimitFilter : IEndpointFilter
{
    private static readonly ConcurrentDictionary<string, RateLimitEntry> _entries = new();
    private readonly int _maxRequests;
    private readonly TimeSpan _window;

    public RateLimitFilter(int maxRequests = 20, int windowSeconds = 60)
    {
        _maxRequests = maxRequests;
        _window = TimeSpan.FromSeconds(windowSeconds);
    }

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var key = context.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        var entry = _entries.GetOrAdd(key, _ => new RateLimitEntry(_maxRequests, _window));

        if (!entry.TryAcquire())
        {
            return Results.StatusCode(429);
        }

        return await next(context);
    }

    private sealed class RateLimitEntry
    {
        private readonly int _maxRequests;
        private readonly TimeSpan _window;
        private int _count;
        private DateTime _windowStart = DateTime.UtcNow;
        private readonly object _lock = new();

        public RateLimitEntry(int maxRequests, TimeSpan window)
        {
            _maxRequests = maxRequests;
            _window = window;
        }

        public bool TryAcquire()
        {
            lock (_lock)
            {
                if (DateTime.UtcNow - _windowStart > _window)
                {
                    _count = 0;
                    _windowStart = DateTime.UtcNow;
                }

                if (_count >= _maxRequests)
                    return false;

                _count++;
                return true;
            }
        }
    }
}
