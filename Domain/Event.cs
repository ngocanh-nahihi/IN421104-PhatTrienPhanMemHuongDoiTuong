namespace EduHub.Ch02.Domain;

/// <summary>Sự kiện do CLB tổ chức.</summary>
public class Event
{
    public Guid Id { get; private set; }
    public Guid ClubId { get; private set; }
    public string Title { get; private set; }
    public DateTime Date { get; private set; }
    public int Capacity { get; private set; }
    public bool IsOnline { get; private set; }

    private Event(Guid clubId, string title, DateTime date, int capacity, bool isOnline)
    {
        Id = Guid.NewGuid();
        ClubId = clubId;
        Title = title;
        Date = date;
        Capacity = capacity;
        IsOnline = isOnline;
    }

    /// <summary>Tạo sự kiện; thuộc về một CLB, có tiêu đề và sức chứa dương.</summary>
    public static Event Create(Guid clubId, string title, DateTime date, int capacity, bool isOnline = false)
    {
        if (clubId == Guid.Empty)
            throw new ArgumentException("Sự kiện phải thuộc một CLB.", nameof(clubId));
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Tiêu đề không được để trống.", nameof(title));
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Sức chứa phải lớn hơn 0.");

        return new Event(clubId, title.Trim(), date, capacity, isOnline);
    }

    /// <summary>Còn chỗ cho lượt đăng ký tiếp theo không?</summary>
    public bool HasCapacity(int registeredCount) => registeredCount < Capacity;
}
