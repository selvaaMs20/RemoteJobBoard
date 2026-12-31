using MediatR;
using Microsoft.EntityFrameworkCore;
using RemoteJobBoard.Core.Enums;
using RemoteJobBoard.Infrastructure.Data;

namespace RemoteJobBoard.Application.Features.Admin.Queries.GetAdminStats;

public class GetAdminStatsHandler : IRequestHandler<GetAdminStatsQuery, AdminStatsDto>
{
    private readonly AppDbContext _context;

    public GetAdminStatsHandler(AppDbContext context) => _context = context;

    public async Task<AdminStatsDto> Handle(
        GetAdminStatsQuery request, CancellationToken ct)
    {
        var weekAgo = DateTime.UtcNow.AddDays(-7);

        return new AdminStatsDto
        {
            TotalUsers = await _context.Users.CountAsync(ct),
            JobSeekers = await _context.Users.CountAsync(u => u.Role == UserRole.JobSeeker, ct),
            Recruiters = await _context.Users.CountAsync(u => u.Role == UserRole.Recruiter, ct),
            TotalCompanies = await _context.Companies.CountAsync(ct),
            UnverifiedCompanies = await _context.Companies.CountAsync(c => !c.IsVerified, ct),
            ActiveJobPosts = await _context.JobPosts.CountAsync(j => j.IsActive, ct),
            TotalApplications = await _context.Applications.CountAsync(ct),
            NewUsersLast7Days = await _context.Users.CountAsync(u => u.CreatedAt >= weekAgo, ct)
        };
    }
}