using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

/// <summary>Observer: được báo khi có sự kiện mới, không biết ai phát tin.</summary>
public interface IEventObserver
{
    void OnEventCreated(Event ev, Club club);
}
