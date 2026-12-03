namespace EduHub.Ch02.Abstractions;

/// <summary>Hợp đồng gửi thông báo (OCP): mỗi kênh là một cài đặt riêng.</summary>
public interface INotificationService
{
    void Send(string to, string message);
}
