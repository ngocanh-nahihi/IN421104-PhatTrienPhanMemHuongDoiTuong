using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Infrastructure;

public sealed class InMemoryClubRepository : IClubRepository
{
    private readonly List<Club> _clubs = [];

    public void Add(Club club)
    {
        ArgumentNullException.ThrowIfNull(club);
        _clubs.Add(club);
    }

    public IReadOnlyList<Club> GetAll() => _clubs.AsReadOnly();

    public Club? GetById(Guid id) => _clubs.FirstOrDefault(c => c.Id == id);
}
