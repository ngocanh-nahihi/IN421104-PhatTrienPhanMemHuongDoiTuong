using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Models;

namespace EduHub.Ch02.Patterns.Strategy;

public sealed class ConsoleReportStrategy : IReportStrategy
{
    public string Name => "Console";

    public string Render(IReadOnlyList<ClubStat> stats) => string.Join("\n",
        stats.Select(s => $"Club: {s.ClubName} | Members: {s.Members} | Events: {s.Events} " +
                          $"| Registered: {s.Registered} | CheckedIn: {s.CheckedIn}"));
}
