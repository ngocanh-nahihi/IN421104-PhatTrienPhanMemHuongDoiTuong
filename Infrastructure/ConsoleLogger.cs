using EduHub.Ch02.Abstractions;

namespace EduHub.Ch02.Infrastructure;

public sealed class ConsoleLogger : IAppLogger
{
    public void Info(string message) => Console.WriteLine($"[LOG] {message}");
}
