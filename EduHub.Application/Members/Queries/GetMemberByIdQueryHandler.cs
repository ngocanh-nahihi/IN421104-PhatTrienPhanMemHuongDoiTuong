using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Members.Queries;

public sealed class GetMemberByIdQueryHandler
{
    private readonly IMemberRepository _repository;

    public GetMemberByIdQueryHandler(IMemberRepository repository) => _repository = repository;

    public Task<Member?> HandleAsync(GetMemberByIdQuery query, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        return _repository.GetByIdAsync(query.Id, ct);
    }
}
