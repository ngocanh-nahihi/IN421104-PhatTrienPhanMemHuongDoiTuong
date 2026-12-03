namespace EduHub.Domain.Entities;

public class Member
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string StudentCode { get; private set; } = string.Empty;
    public DateTime JoinedAt { get; private set; } = DateTime.UtcNow;

    private Member() { }

    public static Member Create(string name, string email, string studentCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Email không hợp lệ.", nameof(email));
        ArgumentException.ThrowIfNullOrWhiteSpace(studentCode);

        return new Member
        {
            Name = name.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            StudentCode = studentCode.Trim()
        };
    }
}
