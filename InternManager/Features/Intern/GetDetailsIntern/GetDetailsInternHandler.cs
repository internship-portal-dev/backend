using InternManager.Common.Utils;
using InternManager.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace InternManager.Features.Intern.GetDetailsIntern
{
    public class GetDetailsInternHandler : IRequestHandler<GetDetailInternQuery, BaseResponse<DetailInternResponse>>
    {
        private readonly InternManagerContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetDetailsInternHandler(InternManagerContext dbContext, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<BaseResponse<DetailInternResponse>> Handle(GetDetailInternQuery request, CancellationToken cancellationToken)
        {
            var role = "";

            var query = _dbContext.Interns
                .Where(i => i.Status == InternStatusEnum.active || i.Status == InternStatusEnum.paused)
                .Include(i => i.IdFacultyNavigation)
                .Include(i => i.IdDepartmentNavigation)
                .Include(i => i.IdPositionNavigation)
                .AsNoTracking();

            if (request.type == "donvi")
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

            var projectedQuery = query
                .GroupJoin(
                    _dbContext.Timesheets,
                    intern => intern.Id,
                    timesheet => timesheet.IdIntern,
                    (intern, timesheets) => new { intern, timesheets }
                )
                .Select(x => new InternDetail
                {
                    FullName = x.intern.FullName,
                    StudentCode = x.intern.StudentCode,
                    Class = x.intern.Class,
                    PhoneNumber = x.intern.PhoneNumber,
                    Email = x.intern.Email,
                    IdCard = x.intern.IdCard,
                    IsFirst = x.intern.IsFirst,
                    Faculty = x.intern.IdFacultyNavigation.Name,
                    Department = x.intern.IdDepartmentNavigation.Name,
                    Position = x.intern.IdPositionNavigation.Name,
                    Batch = x.intern.Batch,
                    Status = x.intern.Status.ToString().ToLower(),
                    HoursTotals = x.timesheets.Sum(t => (short?)t.Hours) ?? 0
                });

            var paginationResult = await projectedQuery.CursorPaginationAsync(
                cursorSelector: i => i.StudentCode,
                limit: request.Limit,
                next: request.Next,
                prev: request.Prev,
                cancellationToken: cancellationToken
            );

            return new BaseResponse<DetailInternResponse>
            {
                Success = true,
                Data = new DetailInternResponse
                {
                    Students = paginationResult.Items,
                     PageInfo = new PageInfo
                     {
                         NextCursor = paginationResult.NextCursor,
                         PrevCursor = paginationResult.PrevCursor,
                         NextPage = !string.IsNullOrEmpty(paginationResult.NextCursor),
                         PrevPage = !string.IsNullOrEmpty(paginationResult.PrevCursor)
                     }
                }
            };
        }
    }
}
