using InternManager.Common.Utils;
using InternManager.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace InternManager.Features.Intern.GetInternStats
{
    public class GetInternStatsHandler : IRequestHandler<GetInternStatsQuery, BaseResponse<GetInternStatsResponse>>
    {
        private readonly InternManagerContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetInternStatsHandler(InternManagerContext dbContext, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<BaseResponse<GetInternStatsResponse>> Handle(GetInternStatsQuery request, CancellationToken cancellationToken)
        {
            var role = "";

            var query = _dbContext.Interns
                        .Where(i => i.Status == InternStatusEnum.active || i.Status == InternStatusEnum.paused)
                        .AsNoTracking();

            if (request.Type == "donvi")
            {
                role = _httpContextAccessor.HttpContext?.User.FindFirstValue("department");
                if (!string.IsNullOrEmpty(role) && short.TryParse(role, out var deptId))
                    query = query.Where(i => i.IdDepartment == deptId);
            }
            else
            {
                role = _httpContextAccessor.HttpContext?.User.FindFirstValue("faculty");
                if (!string.IsNullOrEmpty(role) && short.TryParse(role, out var facId))
                    query = query.Where(i => i.IdFaculty == facId);
            }


            var total = await query.CountAsync(cancellationToken);
            var active = await query.CountAsync(i => i.Status == InternStatusEnum.active, cancellationToken);
            var paused = await query.CountAsync(i => i.Status == InternStatusEnum.paused, cancellationToken);

            return new BaseResponse<GetInternStatsResponse>
            {
                Success = true,
                Data = new GetInternStatsResponse
                {
                    Total = total,
                    Active = active,
                    Paused = paused,
                }
            };
        }
    }
}
