using InternManager.Common.Utils;
using InternManager.Features.Intern.GetDetailsIntern;
using InternManager.Features.Intern.SearchInters;
using InternManager.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace InternManager.Features.Intern.TimeKeeping
{
    public class FilterInternsHandler : IRequestHandler<FilterInternsQuery, BaseResponse<DetailInternResponse>>
    {
        private readonly InternManagerContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FilterInternsHandler(InternManagerContext dbContext, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<BaseResponse<DetailInternResponse>> Handle(FilterInternsQuery request, CancellationToken cancellationToken)
        {
            var role = "";

            var query = _dbContext.Interns
                .Where(i => i.Status == InternStatusEnum.active || i.Status == InternStatusEnum.paused)
                .Include(i => i.IdFacultyNavigation)
                .Include(i => i.IdDepartmentNavigation)
                .Include(i => i.IdPositionNavigation)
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

            if(!string.IsNullOrEmpty(request.Keyword))
                query = query.Where(i => i.FullName.Contains(request.Keyword) || i.StudentCode.Contains(request.Keyword));

            if (!string.IsNullOrEmpty(request.Status))            
                if (Enum.TryParse<InternStatusEnum>(request.Status, true, out var statusEnum))
                    query = query.Where(i => i.Status == statusEnum);

            if (!string.IsNullOrEmpty(request.Position))
                query = query.Where(i => i.IdPositionNavigation.Name == request.Position);

            var projectedQuery = query.Select(i => new InternDetail
            {
                FullName = i.FullName,
                StudentCode = i.StudentCode,
                Class = i.Class,
                PhoneNumber = i.PhoneNumber,
                Email = i.Email,
                IdCard = i.IdCard,
                IsFirst = i.IsFirst,
                Faculty = i.IdFacultyNavigation.Name ?? "",
                Department = i.IdDepartmentNavigation.Name ?? "",
                Position = i.IdPositionNavigation.Name ?? "",
                Batch = i.Batch,
                Status = i.Status.ToString(),
                HoursTotals = _dbContext.Timesheets.Where(t => t.IdIntern == i.Id).Sum(t => t.Hours)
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