using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Models;

namespace EduHub.Ch02.Services;

/// <summary>Tính thống kê; việc trình bày giao cho IReportStrategy (Strategy).</summary>
public sealed class ReportService : IReportService
{
    private readonly IClubRepository _clubs;
    private readonly IEventQuery _events;

    public ReportService(IClubRepository clubs, IEventQuery events)
    {
        _clubs = clubs;
        _events = events;
    }

    public IReadOnlyList<ClubStat> CollectStats()
    {
        var registrationIds = _events.Registrations.Select(r => r.Id).ToHashSet();

        return _clubs.GetAll().Select(club =>
        {
            var clubEvents = _events.Events.Where(e => e.ClubId == club.Id).Select(e => e.Id).ToHashSet();
            return new ClubStat(
                club.Name,
                club.MemberCount(),
                clubEvents.Count,
                _events.Registrations.Count(r => clubEvents.Contains(r.EventId)),
                _events.CheckIns.Count(c => registrationIds.Contains(c.RegistrationId)
                                            && _events.Registrations.Any(r => r.Id == c.RegistrationId
                                                                              && clubEvents.Contains(r.EventId))));
        }).ToList();
    }

    public string Generate(IReportStrategy strategy)
    {
        ArgumentNullException.ThrowIfNull(strategy);
        return strategy.Render(CollectStats());
    }
}
