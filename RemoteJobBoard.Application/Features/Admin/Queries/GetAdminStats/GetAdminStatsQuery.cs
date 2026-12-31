using MediatR;

namespace RemoteJobBoard.Application.Features.Admin.Queries.GetAdminStats;

public record GetAdminStatsQuery() : IRequest<AdminStatsDto>;