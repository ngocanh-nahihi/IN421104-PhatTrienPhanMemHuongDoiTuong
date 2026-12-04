using EduHub.Application.Clubs.Commands;
using EduHub.Application.Clubs.Queries;
using EduHub.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Controllers;

[ApiController]
[Route("api/clubs")]
public sealed class ClubsController : ControllerBase
{
    private readonly GetClubsQueryHandler _getClubs;
    private readonly GetClubByIdQueryHandler _getClubById;
    private readonly CreateClubCommandHandler _createClub;
    private readonly DeleteClubCommandHandler _deleteClub;

    public ClubsController(
        GetClubsQueryHandler getClubs,
        GetClubByIdQueryHandler getClubById,
        CreateClubCommandHandler createClub,
        DeleteClubCommandHandler deleteClub)
    {
        _getClubs = getClubs;
        _getClubById = getClubById;
        _createClub = createClub;
        _deleteClub = deleteClub;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Club>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var clubs = await _getClubs.HandleAsync(new GetClubsQuery(), ct);
        return Ok(clubs);
    }

    /// <summary>Lấy một câu lạc bộ theo Id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Club), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var club = await _getClubById.HandleAsync(new GetClubByIdQuery(id), ct);
        return club is null ? NotFound() : Ok(club);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Club), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateClubRequest request, CancellationToken ct)
    {
        try
        {
            var club = await _createClub.HandleAsync(
                new CreateClubCommand(request.Name, request.Description), ct);
            return CreatedAtAction(nameof(GetById), new { id = club.Id }, club);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try
        {
            await _deleteClub.HandleAsync(new DeleteClubCommand(id), ct);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}

public sealed record CreateClubRequest(string Name, string Description);
