using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Members.Queries;

public sealed class GetMembersQueryHandler
{
    private readonly IMemberRepository _repository;

    public GetMembersQueryHandler(IMemberRepository repository) => _repository = repository;

    public Task<IEnumerable<Member>> HandleAsync(GetMembersQuery query, CancellationToken ct = default) =>
        _repository.GetAllAsync(ct);
}
