using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Members.Commands;

public sealed class AddMemberCommandHandler
{
    private readonly IMemberRepository _repository;

    public AddMemberCommandHandler(IMemberRepository repository) => _repository = repository;

    public async Task<Member> HandleAsync(AddMemberCommand command, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (string.IsNullOrWhiteSpace(command.Name) || command.Name.Trim().Length > 50)
            throw new ArgumentException("Tên thành viên không hợp lệ.", nameof(command));
        if (!command.Email.Contains('@'))
            throw new ArgumentException("Email không hợp lệ.", nameof(command));
        if (string.IsNullOrWhiteSpace(command.StudentCode))
            throw new ArgumentException("MSSV không được để trống.", nameof(command));

        var member = Member.Create(command.Name, command.Email, command.StudentCode);
        await _repository.AddAsync(member, ct);
        return member;
    }
}
