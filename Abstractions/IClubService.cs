using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

/// <summary>Điều phối nghiệp vụ CLB; không tự new repository hay gọi Console/File.</summary>
public interface IClubService
{
    Club CreateClub(string name, string description, string presidentEmail);
    void AddMember(Guid clubId, Member member);
}
