using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs.Commands;

public sealed class CreateClubCommandHandler
{
    private readonly IClubRepository _repository;

    public CreateClubCommandHandler(IClubRepository repository) => _repository = repository;

    public async Task<Club> HandleAsync(CreateClubCommand command, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (string.IsNullOrWhiteSpace(command.Name))
            throw new ArgumentException("Tên câu lạc bộ không được để trống.", nameof(command));
        if (command.Name.Trim().Length > 50)
            throw new ArgumentException("Tên câu lạc bộ tối đa 50 ký tự.", nameof(command));

        var club = Club.Create(command.Name, command.Description);
        await _repository.AddAsync(club, ct);
        return club;
    }
}
