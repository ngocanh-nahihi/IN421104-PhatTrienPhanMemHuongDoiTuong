using EduHub.Ch02.Abstractions;

namespace EduHub.Ch02.Infrastructure;

/// <summary>Cài đặt cụ thể của IAppLogger; chỉ được new trong Program.cs.</summary>
public sealed class ConsoleLogger : IAppLogger
{
    public void Info(string message) => Console.WriteLine($"[LOG] {message}");
}
