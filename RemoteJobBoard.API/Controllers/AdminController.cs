using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RemoteJobBoard.Application.DTOs.Admin;
using RemoteJobBoard.Application.Features.Admin.Commands.VerifyCompany;
using RemoteJobBoard.Application.Features.Admin.Queries.GetAdminStats;
using RemoteJobBoard.Application.Features.Admin.Queries.GetAdminCompanies;

namespace RemoteJobBoard.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminController(IMediator mediator) => _mediator = mediator;

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats() =>
        Ok(await _mediator.Send(new GetAdminStatsQuery()));

    [HttpPatch("companies/{id:guid}/verify")]
    public async Task<IActionResult> VerifyCompany(
        Guid id, [FromBody] SetVerifiedDto dto)
    {
        await _mediator.Send(new VerifyCompanyCommand(id, dto.IsVerified));
        return NoContent();
    }
    [HttpGet("companies")]
    public async Task<IActionResult> GetCompanies(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] string? search = null,
    [FromQuery] bool? isVerified = null)
    {
        var result = await _mediator.Send(
            new GetAdminCompaniesQuery(pageNumber, pageSize, search, isVerified));
        return Ok(result);
    }
}