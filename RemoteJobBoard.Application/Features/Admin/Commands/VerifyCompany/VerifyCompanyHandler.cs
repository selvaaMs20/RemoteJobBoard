using MediatR;
using Microsoft.EntityFrameworkCore;
using RemoteJobBoard.Core.Exceptions;
using RemoteJobBoard.Infrastructure.Data;

namespace RemoteJobBoard.Application.Features.Admin.Commands.VerifyCompany;

public class VerifyCompanyHandler : IRequestHandler<VerifyCompanyCommand>
{
    private readonly AppDbContext _context;

    public VerifyCompanyHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(VerifyCompanyCommand request, CancellationToken ct)
    {
        // 1. Look up the company in the database
        var company = await _context.Companies
            .FirstOrDefaultAsync(c => c.Id == request.CompanyId, ct);

        // 2. If it does not exist, stop with a 404
        if (company is null)
            throw new NotFoundException("Company", request.CompanyId);

        // 3. Change the flag
        company.IsVerified = request.IsVerified;
        company.UpdatedAt = DateTime.UtcNow;

        // 4. Save to the database
        await _context.SaveChangesAsync(ct);
    }
}