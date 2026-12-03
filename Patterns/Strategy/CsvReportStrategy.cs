using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Models;

namespace EduHub.Ch02.Patterns.Strategy;

public sealed class CsvReportStrategy : IReportStrategy
{
    public string Name => "CSV";

    public string Render(IReadOnlyList<ClubStat> stats) =>
        "Club,Members,Events,Registered,CheckedIn\n" + string.Join("\n",
            stats.Select(s => $"\"{s.ClubName}\",{s.Members},{s.Events},{s.Registered},{s.CheckedIn}"));
}
