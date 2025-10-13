using InternManager.Common.Utils;
using InternManager.Features.Student.GetStudents;
using InternManager.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace InternManager.Features.Student.GetProfile
{
    public class GetProfileHandler : IRequestHandler<GetProfileQuery, BaseResponse<GetProfileResponse>>
    {
        private readonly InternManagerContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetProfileHandler(InternManagerContext dbContext, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<BaseResponse<GetProfileResponse>> Handle(GetProfileQuery request, CancellationToken cancellationToken)
        {
            var idUser = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (idUser == null) return new BaseResponse<GetProfileResponse> { Message = "Có lỗi xảy ra" };

            var intern = await _dbContext.Interns.Include(p => p.IdFacultyNavigation)
                .Include(p => p.IdDepartmentNavigation)
                .Include(p => p.IdProjectNavigation)
                .Include(p => p.IdLecturerNavigation)
                .Include(p => p.IdReports)
                .FirstOrDefaultAsync(p => p.Id == idUser, cancellationToken);
            if (intern == null) return new BaseResponse<GetProfileResponse> { Message = "Có lỗi xảy ra" };

            var today = DateOnly.FromDateTime(DateTime.Now);

            var timesheet = await _dbContext.Timesheets.Where(p => p.IdIntern == idUser).Select(p => new { p.Hours, p.WorkDay }).ToListAsync(cancellationToken);

            var daysTotals = timesheet.Count;
            var hoursTotals = timesheet.Sum(p => p.Hours);
            var hoursThisMonth = timesheet.Where(p => p.WorkDay.Year == today.Year && p.WorkDay.Month == today.Month).Sum(p => p.Hours);

            var dayOfWeek = today.DayOfWeek;
            var daysToMonday = dayOfWeek == DayOfWeek.Sunday ? 6 : (int)dayOfWeek - 1;
            var startOfWeek = today.AddDays(-daysToMonday);
            var endOfWeek = startOfWeek.AddDays(6);

            var timeSheets = timesheet.Where(p => p.WorkDay >= startOfWeek && p.WorkDay <= endOfWeek).Select(t => new Daily
            {
                Date = t.WorkDay.ToDateTime(TimeOnly.MinValue),
                Hours = t.Hours
            }).ToList();

            var monthlySummary = timesheet
                .GroupBy(p => new { p.WorkDay.Year, p.WorkDay.Month })
                .OrderByDescending(p => p.Key.Year).ThenByDescending(p => p.Key.Month)
                .Select(g => new Monthly
                {
                    MonthYear = "Tháng " + g.Key.Month + ", " + g.Key.Year,
                    Hours = g.Sum(p => p.Hours)
                }).ToList();

            var reports = intern.IdReports.Select(p => new Report
            {
                Title = p.Title,
                Note = p.Note,
            }).ToList();

            return new BaseResponse<GetProfileResponse>()
            {
                Success = true,
                Data = new GetProfileResponse()
                {
                    FullName = intern.FullName,
                    HoursTotals = hoursTotals,
                    HoursThisMonth = hoursThisMonth,
                    DaysTotals = daysTotals,
                    Faculty = intern.IdFacultyNavigation.Faculty1,
                    Department = intern.IdDepartmentNavigation.Department1,
                    Batch = intern.Batch,
                    Project = intern.IdProjectNavigation?.Name ?? "không có project",
                    Status = intern.Status.ToString(),
                    TimeSheet = timeSheets,
                    MonthlySummary = monthlySummary,
                    Report = reports,
                    Advisor = new Teacher
                    {
                        FullName = intern.IdLecturerNavigation.FullName ,
                        Avatar = intern.IdLecturerNavigation.Avatar,
                        Faculty =intern.IdLecturerNavigation.IdFacultyNavigation.Faculty1,
                        PhoneNumber = intern.IdLecturerNavigation.PhoneNumber
                    }
                }
            };
        }
    }
}
