using EduHub.Ch02.Abstractions;

namespace EduHub.Ch02.Infrastructure;

public sealed class SlackNotificationService : INotificationService
{
    public void Send(string to, string message) => Console.WriteLine($"[SLACK] to {to}: {message}");
}
