using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Infrastructure;
using EduHub.Ch02.Models;

namespace EduHub.Ch02.Patterns.Factory;

/// <summary>Factory: quyết định tạo kênh nào; nơi gọi chỉ truyền enum.</summary>
public sealed class NotificationServiceFactory : INotificationServiceFactory
{
    public INotificationService Create(NotificationChannel channel) => channel switch
    {
        NotificationChannel.Email => new EmailNotificationService(),
        NotificationChannel.Sms => new SmsNotificationService(),
        NotificationChannel.Slack => new SlackNotificationService(),
        _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, "Kênh không hợp lệ.")
    };
}
