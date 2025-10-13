using InternManager.Common.Utils;
using InternManager.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InternManager.Features.Apartment.GetDashboard
{
    public class GetDashboardhandler : IRequestHandler<GetDashboardQuery, BaseResponse<GetDashboardResponse>>
    {
        private readonly InternManagerContext _dbContext;

        public GetDashboardhandler(InternManagerContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BaseResponse<GetDashboardResponse>> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
        {
            var timeSheet = await _dbContext.Timesheets
                 .GroupBy(t => t.IdIntern)
                 .Select(g => new
                 {
                     IdIntern = g.Key,
                     HoursTotals = g.Sum(x => x.Hours),
                     HoursThisMonth = g.Where(x => x.WorkDay.Year == DateTime.Now.Year
                                                 && x.WorkDay.Month == DateTime.Now.Month).Sum(x => x.Hours)
                 })
                 .ToDictionaryAsync(x => x.IdIntern);

            var activeOrPausedInterns = _dbContext.Interns.OrderBy(p => p.Id)
                .Where(p => (p.Status == InternStatusEnum.active || p.Status == InternStatusEnum.paused) && string.Compare(p.Id,request.LastId)>0)
                .Take(request.Limit+1);

            var students = await activeOrPausedInterns.Select(p=> new Student
            {
                Id = p.Id,
                FullName = p.FullName,
                Avatar = p.Avatar,
                Batch = p.Batch,
                HoursTotals = 0,
                HoursThisMonth = 0,
                Faculty = p.IdFacultyNavigation.Faculty1,
                Status = p.Status.ToString(),
            }).ToListAsync();

            var statusInterns = students
                             .GroupBy(p => Enum.Parse<InternStatusEnum>(p.Status))
                             .ToDictionary(g => g.Key, g => g.Count());

            foreach (var i in students)
            {
                if (timeSheet.TryGetValue(i.Id, out var data))
                {
                    i.HoursTotals = data.HoursTotals;
                    i.HoursThisMonth = data.HoursThisMonth;
                }
            }

            bool nextPage = students.Count() > request.Limit;

            return new BaseResponse<GetDashboardResponse>()
            {
                Success = true,
                Data = new GetDashboardResponse
                {
                    StatusActive = statusInterns.GetValueOrDefault(InternStatusEnum.active,0),
                    StatusPaused = statusInterns.GetValueOrDefault(InternStatusEnum.paused,0),
                    PageInfo = new PageInfo
                    {
                        NextCursor = nextPage ? activeOrPausedInterns.Last().Id : 0,
                        PrevCursor = null,
                        NextPage = nextPage,
                        PrevPage = false
                    },
                    Students = students
                }
            };
        }
    }
}
