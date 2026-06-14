namespace BRB.Application.Common.Interfaces;

public interface INotificationService
{
    Task SendPushAsync(Guid userId, string title, string body, Dictionary<string, string>? data = null);
    Task SendSmsAsync(string phoneNumber, string message);
}
