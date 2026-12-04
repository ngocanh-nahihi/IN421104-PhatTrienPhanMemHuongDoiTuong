using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Infrastructure;

public sealed class InMemoryClubRepository : IClubRepository
{
    // Scoped repo nhưng dữ liệu phải sống qua nhiều request.
    private static readonly List<Club> _clubs = [];
    private static readonly object _lock = new();

    public Task<IEnumerable<Club>> GetAllAsync(CancellationToken ct = default)
    {
        lock (_lock)
            return Task.FromResult<IEnumerable<Club>>(_clubs.ToList());
    }

    public Task<Club?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
            return Task.FromResult(_clubs.FirstOrDefault(c => c.Id == id));
    }

    public Task AddAsync(Club club, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(club);
        lock (_lock)
            _clubs.Add(club);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Club club, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(club);
        lock (_lock)
        {
            var index = _clubs.FindIndex(c => c.Id == club.Id);
            if (index >= 0) _clubs[index] = club;
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
            _clubs.RemoveAll(c => c.Id == id);
        return Task.CompletedTask;
    }
}
