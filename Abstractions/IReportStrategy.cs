using EduHub.Ch02.Models;

namespace EduHub.Ch02.Abstractions;

/// <summary>Strategy: một cách trình bày báo cáo.</summary>
public interface IReportStrategy
{
    string Name { get; }
    string Render(IReadOnlyList<ClubStat> stats);
}
