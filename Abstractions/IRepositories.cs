using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

/// <summary>Chỉ đọc CLB — tách để bản read-only không phải cài Add (ISP/LSP).</summary>
public interface IClubReader
{
    IReadOnlyList<Club> GetAll();
    Club? GetById(Guid id);
}

/// <summary>Kho CLB có ghi; kế thừa hợp đồng đọc.</summary>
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
