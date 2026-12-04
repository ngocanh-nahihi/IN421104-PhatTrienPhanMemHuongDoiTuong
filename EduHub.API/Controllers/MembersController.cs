using EduHub.Application.Members.Commands;
using EduHub.Application.Members.Queries;
using EduHub.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Controllers;

[ApiController]
[Route("api/members")]
public sealed class MembersController : ControllerBase
{
    private readonly GetMembersQueryHandler _getMembers;
    private readonly GetMemberByIdQueryHandler _getMemberById;
    private readonly AddMemberCommandHandler _addMember;

    public MembersController(
        GetMembersQueryHandler getMembers,
        GetMemberByIdQueryHandler getMemberById,
        AddMemberCommandHandler addMember)
    {
        _getMembers = getMembers;
        _getMemberById = getMemberById;
        _addMember = addMember;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Member>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var members = await _getMembers.HandleAsync(new GetMembersQuery(), ct);
        return Ok(members);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Member), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var member = await _getMemberById.HandleAsync(new GetMemberByIdQuery(id), ct);
        return member is null ? NotFound() : Ok(member);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Member), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] AddMemberRequest request, CancellationToken ct)
    {
        try
        {
            var member = await _addMember.HandleAsync(
                new AddMemberCommand(request.Name, request.Email, request.StudentCode), ct);
            return CreatedAtAction(nameof(GetById), new { id = member.Id }, member);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public sealed record AddMemberRequest(string Name, string Email, string StudentCode);
