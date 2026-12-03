using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

public interface IClubReader
{
    IReadOnlyList<Club> GetAll();
    Club? GetById(Guid id);
}

public interface IClubRepository : IClubReader
{
    void Add(Club club);
}

public interface IMemberRepository
{
    void Add(Member member);
    IReadOnlyList<Member> GetAll();
    Member? GetById(Guid id);
}
