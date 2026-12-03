using EduHub.Ch02.Models;

namespace EduHub.Ch02.Abstractions;

public interface IReportService
{
    IReadOnlyList<ClubStat> CollectStats();
    string Generate(IReportStrategy strategy);
}
