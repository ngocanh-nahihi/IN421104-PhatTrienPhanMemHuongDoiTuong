using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Infrastructure;

public sealed class InMemoryMemberRepository : IMemberRepository
{
    private readonly List<Member> _members = [];

    public void Add(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);
        _members.Add(member);
    }

    public IReadOnlyList<Member> GetAll() => _members.AsReadOnly();

    public Member? GetById(Guid id) => _members.FirstOrDefault(m => m.Id == id);
}
