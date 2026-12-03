using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

public interface IClubService
{
    Club CreateClub(string name, string description, string presidentEmail);
    void AddMember(Guid clubId, Member member);
}
