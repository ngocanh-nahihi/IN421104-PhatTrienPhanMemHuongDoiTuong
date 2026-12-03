namespace EduHub.Ch02.Domain;

public static class RegistrationStatus
{
    public const string Pending = "Pending";
    public const string Confirmed = "Confirmed";
    public const string Cancelled = "Cancelled";
}

/// <summary>Phiếu đăng ký của thành viên cho một sự kiện.</summary>
public class Registration
{
    public Guid Id { get; private set; }
    public Guid MemberId { get; private set; }
    public Guid EventId { get; private set; }
    public DateTime RegisteredAt { get; private set; }
    public string Status { get; private set; }

    private Registration(Guid memberId, Guid eventId)
    {
        Id = Guid.NewGuid();
        MemberId = memberId;
        EventId = eventId;
        RegisteredAt = DateTime.UtcNow;
        Status = RegistrationStatus.Pending;
    }

    public static Registration Create(Guid memberId, Guid eventId)
    {
        if (memberId == Guid.Empty) throw new ArgumentException("Thiếu MemberId.", nameof(memberId));
        if (eventId == Guid.Empty) throw new ArgumentException("Thiếu EventId.", nameof(eventId));

        return new Registration(memberId, eventId);
    }

    /// <summary>Chỉ xác nhận được phiếu đang Pending.</summary>
    public void Confirm()
    {
        if (Status != RegistrationStatus.Pending)
            throw new InvalidOperationException($"Không thể xác nhận phiếu đang ở trạng thái {Status}.");
        Status = RegistrationStatus.Confirmed;
    }

    /// <summary>Hủy phiếu; không hủy lại phiếu đã hủy.</summary>
    public void Cancel()
    {
        if (Status == RegistrationStatus.Cancelled)
            throw new InvalidOperationException("Phiếu đã được hủy trước đó.");
        Status = RegistrationStatus.Cancelled;
    }
}
