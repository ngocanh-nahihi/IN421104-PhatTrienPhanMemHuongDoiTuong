using EduHub.Ch02.Abstractions;

namespace EduHub.Ch02.Infrastructure;

public sealed class SmsNotificationService : INotificationService
{
    public void Send(string to, string message) => Console.WriteLine($"[SMS] to {to}: {message}");
}
