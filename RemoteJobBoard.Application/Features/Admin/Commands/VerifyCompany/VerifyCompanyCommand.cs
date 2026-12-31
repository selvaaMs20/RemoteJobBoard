using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemoteJobBoard.Application.Features.Admin.Commands.VerifyCompany
{
    public record VerifyCompanyCommand(Guid CompanyId, bool IsVerified) : IRequest;
}
