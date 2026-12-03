using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Infrastructure;

public sealed class InMemoryMemberRepository : IMemberRepository
{
    private static readonly List<Member> _members = [];
    private static readonly object _lock = new();

    public Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
    {
        lock (_lock)
            return Task.FromResult<IEnumerable<Member>>(_members.ToList());
    }

    public Task<Member?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
            return Task.FromResult(_members.FirstOrDefault(m => m.Id == id));
    }

    public Task AddAsync(Member member, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(member);
        lock (_lock)
            _members.Add(member);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
            _members.RemoveAll(m => m.Id == id);
        return Task.CompletedTask;
    }
}
