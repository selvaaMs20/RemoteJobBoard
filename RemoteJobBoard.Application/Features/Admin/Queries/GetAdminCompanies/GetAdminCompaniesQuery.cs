using MediatR;
using RemoteJobBoard.Application.DTOs.Admin;
using RemoteJobBoard.Application.DTOs.Common;

namespace RemoteJobBoard.Application.Features.Admin.Queries.GetAdminCompanies;

public record GetAdminCompaniesQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? Search = null,
    bool? IsVerified = null
) : IRequest<PagedResultDto<AdminCompanyDto>>;