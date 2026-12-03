using EduHub.Ch02.Models;

namespace EduHub.Ch02.Abstractions;

public interface INotificationServiceFactory
{
    INotificationService Create(NotificationChannel channel);
}
