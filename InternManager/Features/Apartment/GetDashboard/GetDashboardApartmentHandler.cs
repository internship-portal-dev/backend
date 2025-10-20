using InternManager.Common.Utils;
using InternManager.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InternManager.Features.department.GetDashboard
{
    public class GetDashboarddepartmentHandler : IRequestHandler<GetDashboarddepartmentQuery, BaseResponse<GetDashboarddepartmentResponse>>
    {
        private readonly InternManagerContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetDashboarddepartmentHandler(InternManagerContext dbContext, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<BaseResponse<GetDashboarddepartmentResponse>> Handle(GetDashboarddepartmentQuery request, CancellationToken cancellationToken)
        {
            var departmentIdClaim = _httpContextAccessor.HttpContext?.User.FindFirst("departmentId")?.Value;
            int.TryParse(departmentIdClaim, out var departmentId);

            var activeOrPausedInterns = Enumerable.Empty<Intern>().AsQueryable();
            bool nextPage = false;
            bool prevPage = false;
            string? nextCursor = null;
            string? prevCursor = null;


            if (request.Direction.ToLower() == "next")
            {
                 activeOrPausedInterns = _dbContext.Interns.OrderBy(p => p.Id)
                .Where(p => (p.Status == InternStatusEnum.active || p.Status == InternStatusEnum.paused) && string.Compare(p.Id, request.LastId) > 0 && p.IdDepartment== departmentId)
                .Take(request.Limit + 1);
            }
            else
            {
                 activeOrPausedInterns = _dbContext.Interns.OrderByDescending(p => p.Id)
                .Where(p => (p.Status == InternStatusEnum.active || p.Status == InternStatusEnum.paused) && string.Compare(p.Id, request.LastId) < 0 && p.IdDepartment == departmentId)
                .Take(request.Limit + 1);
            }

            var statusInterns = activeOrPausedInterns.GroupBy(p => p.Status).ToDictionary(g => g.Key, g => g.Count());

            var timeSheet = await _dbContext.Timesheets
                                    .Where(t => activeOrPausedInterns.Select(i => i.Id).Contains(t.IdIntern))
                                    .GroupBy(t => t.IdIntern)
                                    .Select(g => new
                                    {
                                        IdIntern = g.Key,
                                        HoursTotals = g.Sum(x => x.Hours),
                                        HoursThisMonth = g.Where(x => x.WorkDay.Year == DateTime.Now.Year
                                                                   && x.WorkDay.Month == DateTime.Now.Month).Sum(x => x.Hours)
                                    })
                                    .ToDictionaryAsync(x => x.IdIntern);

            var studentsList = await activeOrPausedInterns.Select(p=> new Student
            {
                Id = p.Id,
                FullName = p.FullName,
                Avatar = p.Avatar,
                Batch = p.Batch,
                HoursTotals = 0,
                HoursThisMonth = 0,
                Faculty = p.IdFacultyNavigation.Faculty1,
                Status = p.Status,
            }).ToListAsync();

            if (request.Direction.ToLower() == "prev") studentsList.Reverse();

            foreach (var i in studentsList)
            {
                if (timeSheet.TryGetValue(i.Id, out var data))
                {
                    i.HoursTotals = data.HoursTotals;
                    i.HoursThisMonth = data.HoursThisMonth;
                }
            }

            if (request.Direction =="next")
            {
                 nextPage = studentsList.Count() > request.Limit;
                 nextCursor = nextPage ? studentsList.Last().Id : null;
                 prevPage = request.LastId != string.Empty;
                 prevCursor = studentsList.First().Id;
            }
            else
            {
                nextPage = request.LastId != string.Empty;
                nextCursor = studentsList.Last().Id;
                prevPage = studentsList.Count() > request.Limit;
                prevCursor = prevPage ? studentsList.First().Id : null;
            }


            return new BaseResponse<GetDashboarddepartmentResponse>()
            {
                Success = true,
                Data = new GetDashboarddepartmentResponse
                {
                    StatusActive = statusInterns.GetValueOrDefault(InternStatusEnum.active, 0),
                    StatusPaused = statusInterns.GetValueOrDefault(InternStatusEnum.paused, 0),
                    PageInfo = new PageInfo
                    {
                        NextCursor = nextCursor,
                        PrevCursor = prevCursor,
                        NextPage = nextPage,
                        PrevPage = prevPage,
                    },
                    Students = studentsList.Take(request.Limit).ToList()
                }
            };
        }
    }
}
