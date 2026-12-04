using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs.Queries;

public sealed class GetClubByIdQueryHandler
{
    private readonly IClubRepository _repository;

    public GetClubByIdQueryHandler(IClubRepository repository) => _repository = repository;

    public Task<Club?> HandleAsync(GetClubByIdQuery query, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        return _repository.GetByIdAsync(query.Id, ct);
    }
}
