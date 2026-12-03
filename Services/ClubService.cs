using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Services;

/// <summary>
/// Thay thế ClubManager: chỉ điều phối. Mọi việc khác giao cho domain,
/// repository, logger và notifier — tất cả nhận qua constructor (DIP).
/// </summary>
public sealed class ClubService : IClubService
{
    private readonly IClubRepository _clubs;
    private readonly IMemberRepository _members;
    private readonly INotificationService _notifier;
    private readonly IAppLogger _logger;

    public ClubService(
        IClubRepository clubs,
        IMemberRepository members,
        INotificationService notifier,
        IAppLogger logger)
    {
        _clubs = clubs;
        _members = members;
        _notifier = notifier;
        _logger = logger;
    }

    public Club CreateClub(string name, string description, string presidentEmail)
    {
        var club = Club.Create(name, description);          // domain tự kiểm tra tên
        _clubs.Add(club);                                   // repository lưu
        _logger.Info($"Club created: {club.Name}");
        _notifier.Send(presidentEmail, $"CLB '{club.Name}' đã được tạo");
        return club;
    }

    public void AddMember(Guid clubId, Member member)
    {
        var club = _clubs.GetById(clubId)
            ?? throw new KeyNotFoundException($"Không tìm thấy CLB {clubId}.");

        club.AddMember(member);                             // method hành vi của domain
        _members.Add(member);
        _logger.Info($"Member added: {member} -> {club.Name}");
    }
}
