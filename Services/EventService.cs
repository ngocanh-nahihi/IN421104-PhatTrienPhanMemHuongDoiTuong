using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Services;

/// <summary>
/// Điều phối sự kiện, đăng ký và điểm danh. Ký nhiều interface nhỏ (ISP)
/// và phát tin cho mọi observer đã đăng ký khi có sự kiện mới.
/// </summary>
public sealed class EventService :
    IEventPlanner, IEventRegistration, IEventCheckIn, IEventQuery, IEventPublisher
{
    private readonly IClubRepository _clubs;
    private readonly IAppLogger _logger;
    private readonly List<IEventObserver> _observers = [];
    private readonly List<Event> _events = [];
    private readonly List<Registration> _registrations = [];
    private readonly List<CheckIn> _checkIns = [];

    public EventService(IClubRepository clubs, IAppLogger logger)
    {
        _clubs = clubs;
        _logger = logger;
    }

    public void Subscribe(IEventObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        _observers.Add(observer);
    }

    public Event CreateEvent(Guid clubId, string title, DateTime date, int capacity)
    {
        var club = _clubs.GetById(clubId)
            ?? throw new KeyNotFoundException($"Không tìm thấy CLB {clubId}.");

        var ev = Event.Create(club.Id, title, date, capacity);
        _events.Add(ev);
        _logger.Info($"Event persisted: '{ev.Title}' ({club.Name})");

        // Snapshot để observer có thể Subscribe/Unsubscribe trong lúc duyệt.
        foreach (var observer in _observers.ToList())
            observer.OnEventCreated(ev, club);

        return ev;
    }

    public Registration Register(Guid eventId, Guid memberId)
    {
        var ev = _events.FirstOrDefault(e => e.Id == eventId)
            ?? throw new KeyNotFoundException($"Không tìm thấy sự kiện {eventId}.");
        if (!ev.HasCapacity(_registrations.Count(r => r.EventId == eventId)))
            throw new InvalidOperationException($"Sự kiện '{ev.Title}' đã đầy.");

        var registration = Registration.Create(memberId, eventId);
        _registrations.Add(registration);
        _logger.Info($"Registered: {memberId} -> {ev.Title}");
        return registration;
    }

    public void Confirm(Guid registrationId) => Find(registrationId).Confirm();

    public void Cancel(Guid registrationId) => Find(registrationId).Cancel();

    public CheckIn CheckIn(Guid registrationId, string method)
    {
        var checkIn = Domain.CheckIn.Create(Find(registrationId), method);
        _checkIns.Add(checkIn);
        _logger.Info(checkIn.Summary());
        return checkIn;
    }

    public IReadOnlyList<Event> Events => _events.AsReadOnly();
    public IReadOnlyList<Registration> Registrations => _registrations.AsReadOnly();
    public IReadOnlyList<CheckIn> CheckIns => _checkIns.AsReadOnly();

    private Registration Find(Guid id) =>
        _registrations.FirstOrDefault(r => r.Id == id)
        ?? throw new KeyNotFoundException($"Không tìm thấy phiếu {id}.");
}
