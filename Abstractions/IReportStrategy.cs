using EduHub.Ch02.Models;

namespace EduHub.Ch02.Abstractions;

public interface IReportStrategy
{
    string Name { get; }
    string Render(IReadOnlyList<ClubStat> stats);
}
