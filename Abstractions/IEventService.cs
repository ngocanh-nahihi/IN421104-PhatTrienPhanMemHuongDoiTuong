using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

// ISP: thay vì một IEventService "béo", tách theo nhu cầu từng bên dùng.
public interface IEventPlanner
{
    Event CreateEvent(Guid clubId, string title, DateTime date, int capacity);
}

public interface IEventRegistration
{
    Registration Register(Guid eventId, Guid memberId);
    void Confirm(Guid registrationId);
    void Cancel(Guid registrationId);
}

public interface IEventCheckIn
{
    CheckIn CheckIn(Guid registrationId, string method);
}

public interface IEventQuery
{
    IReadOnlyList<Event> Events { get; }
    IReadOnlyList<Registration> Registrations { get; }
    IReadOnlyList<CheckIn> CheckIns { get; }
}

/// <summary>Chỉ đăng ký người nghe; không bắt bên gọi biết các method khác.</summary>
public interface IEventPublisher
{
    void Subscribe(IEventObserver observer);
}
