using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Patterns.Observer;

/// <summary>Observer gửi email cho mọi thành viên khi có sự kiện mới.</summary>
public sealed class EmailNotifier : IEventObserver
{
    private readonly INotificationService _notifier;
    private readonly string _recipient;

    public EmailNotifier(INotificationService notifier, string recipient)
    {
        _notifier = notifier;
        _recipient = recipient;
    }

    public void OnEventCreated(Event ev, Club club) =>
        _notifier.Send(_recipient, $"New event '{ev.Title}' at {club.Name} ...");
}
