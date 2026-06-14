using BRB.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace BRB.Infrastructure.Messaging.Inbox;

public sealed class InboxMessageHandler
{
    private readonly Persistence.AppDbContext _context;
    private readonly ILogger<InboxMessageHandler> _logger;

    public InboxMessageHandler(Persistence.AppDbContext context, ILogger<InboxMessageHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<bool> TryProcessAsync<TMessage>(
        string messageId,
        TMessage message,
        Func<TMessage, Task> handler,
        CancellationToken ct = default)
    {
        var messageType = typeof(TMessage).FullName!;

        var exists = await _context.InboxMessages
            .AnyAsync(m => m.MessageId == messageId && m.Type == messageType, ct);

        if (exists)
        {
            _logger.LogWarning("Duplicate message {MessageId} of type {Type} received.", messageId, messageType);
            return false;
        }

        var inboxMessage = new InboxMessage
        {
            Id = Guid.NewGuid(),
            MessageId = messageId,
            Type = messageType,
            Content = JsonConvert.SerializeObject(message),
            ReceivedAtUtc = DateTime.UtcNow,
        };

        _context.InboxMessages.Add(inboxMessage);

        try
        {
            await handler(message);
            inboxMessage.ProcessedAtUtc = DateTime.UtcNow;
            await _context.SaveChangesAsync(ct);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process inbox message {MessageId}", messageId);
            inboxMessage.Error = ex.ToString();
            await _context.SaveChangesAsync(ct);
            throw;
        }
    }
}
