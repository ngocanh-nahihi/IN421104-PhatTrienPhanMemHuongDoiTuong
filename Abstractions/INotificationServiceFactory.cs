using EduHub.Ch02.Models;

namespace EduHub.Ch02.Abstractions;

/// <summary>Factory: nơi gọi chỉ nói cần kênh nào, không new class cụ thể.</summary>
public interface INotificationServiceFactory
{
    INotificationService Create(NotificationChannel channel);
}
