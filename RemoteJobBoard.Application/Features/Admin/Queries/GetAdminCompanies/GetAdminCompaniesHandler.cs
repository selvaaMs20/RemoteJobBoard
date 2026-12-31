using MediatR;
using Microsoft.EntityFrameworkCore;
using RemoteJobBoard.Application.DTOs.Admin;
using RemoteJobBoard.Application.DTOs.Common;
using RemoteJobBoard.Infrastructure.Data;

namespace RemoteJobBoard.Application.Features.Admin.Queries.GetAdminCompanies;

public class GetAdminCompaniesHandler
    : IRequestHandler<GetAdminCompaniesQuery, PagedResultDto<AdminCompanyDto>>
{
    private readonly AppDbContext _context;

    public GetAdminCompaniesHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResultDto<AdminCompanyDto>> Handle(
        GetAdminCompaniesQuery request, CancellationToken ct)
    {
        // 1. Keep page values sensible
        var page = Math.Max(1, request.PageNumber);
        var size = Math.Clamp(request.PageSize, 1, 100);

        // 2. Start with all companies (read-only, so no tracking)
        var query = _context.Companies.AsNoTracking().AsQueryable();

        // 3. Apply the filters the admin chose
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.Trim().ToLower();
            query = query.Where(c => c.Name.ToLower().Contains(s));
        }

        if (request.IsVerified.HasValue)
            query = query.Where(c => c.IsVerified == request.IsVerified.Value);

        // 4. Count BEFORE paging, so the UI knows the total
        var total = await query.CountAsync(ct);

        // 5. Get one page, shaped straight into the DTO
        var items = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(c => new AdminCompanyDto
            {
                Id = c.Id,
                Name = c.Name,
                Location = c.Location,
                Industry = c.Industry,
                Website = c.Website,
                IsVerified = c.IsVerified,
                OwnerName = c.Owner.Name,
                OwnerEmail = c.Owner.Email,
                JobPostCount = c.JobPosts.Count,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync(ct);

        // 6. Wrap it with the paging details
        return new PagedResultDto<AdminCompanyDto>
        {
            Items = items,
            TotalCount = total,
            PageNumber = page,
            PageSize = size
        };
    }
}