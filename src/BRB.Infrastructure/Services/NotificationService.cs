using BRB.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace BRB.Infrastructure.Services;

public sealed class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    public Task SendPushAsync(Guid userId, string title, string body, Dictionary<string, string>? data = null)
    {
        _logger.LogInformation("Push notification to user {UserId}: {Title} - {Body}", userId, title, body);
        return Task.CompletedTask;
    }

    public Task SendSmsAsync(string phoneNumber, string message)
    {
        _logger.LogInformation("SMS to {Phone}: {Message}", phoneNumber, message);
        return Task.CompletedTask;
    }
}
