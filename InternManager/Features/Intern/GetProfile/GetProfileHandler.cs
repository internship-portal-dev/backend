using InternManager.Common.Utils;
using InternManager.Features.Intern.GetStudents;
using InternManager.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace InternManager.Features.Intern.GetProfile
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
            var studentCode = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(studentCode)) 
                return new BaseResponse<GetProfileResponse> { Message = "Có lỗi xảy ra" };

            var intern = await _dbContext.Interns
                .Include(p => p.IdFacultyNavigation)
                .Include(p => p.IdDepartmentNavigation)
                .Include(p => p.IdProjectNavigation)
                .Include(p => p.IdLecturerNavigation)
                .ThenInclude(l => l.IdFacultyNavigation)
                .Include(p => p.IdReportsNavi)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.StudentCode == studentCode, cancellationToken);
            if (intern == null) return new BaseResponse<GetProfileResponse> { Message = "Không tìm thấy thông tin sinh viên" };

            var today = DateOnly.FromDateTime(DateTime.Now);

            var timesheet = await _dbContext.Timesheets.Where(p => p.IdIntern == intern.Id)
                .Select(p => new { p.Hours, p.WorkDay }).ToListAsync(cancellationToken);

            var daysToMonday = today.DayOfWeek == DayOfWeek.Sunday ? 6 : (int)today.DayOfWeek - 1;
            var startOfWeek = today.AddDays(-daysToMonday);
            var endOfWeek = startOfWeek.AddDays(6);

            return new BaseResponse<GetProfileResponse>()
            {
                Success = true,
                Data = new GetProfileResponse()
                {
                    FullName = intern.FullName,
                    HoursTotals = timesheet.Sum(p=>p.Hours),
                    HoursThisMonth = timesheet.Where(p => p.WorkDay.Year == today.Year && p.WorkDay.Month == today.Month).Sum(p => p.Hours),
                    DaysTotals = timesheet.Count,
                    Faculty = intern.IdFacultyNavigation?.Name ?? "",
                    Department = intern.IdDepartmentNavigation?.Name ?? "",
                    Batch = intern.Batch,
                    Project = intern.IdProjectNavigation?.Name ?? "không có project",
                    Status = intern.Status.ToString(),
                    TimeSheet = timesheet.Where(p => p.WorkDay >= startOfWeek && p.WorkDay <= endOfWeek).Select(t => new Daily
                    {
                        Day = t.WorkDay.ToDateTime(TimeOnly.MinValue),
                        Hours = t.Hours
                    }).ToList(),
                    MonthlySummary = timesheet
                        .GroupBy(p => new { p.WorkDay.Year, p.WorkDay.Month })
                        .OrderByDescending(p => p.Key.Year).ThenByDescending(p => p.Key.Month)
                         .Select(g => new Monthly
                        {
                            Month = "Tháng " + g.Key.Month + ", " + g.Key.Year,
                            Hours = g.Sum(p => p.Hours)
                        }).ToList(),
                    Report = intern.IdReportsNavi.Select(p => new Report
                            {
                                Title = p.Title,
                                Note = p.Note,
                            }).ToList(),
                    Advisor = new Lecturer
                            {
                                FullName = intern.IdLecturerNavigation?.FullName ?? "Chưa có GVHD",
                                Faculty = intern.IdLecturerNavigation?.IdFacultyNavigation?.Name ?? "",
                                PhoneNumber = intern.IdLecturerNavigation?.PhoneNumber ?? ""
                            }
                }
            };
        }
    }
}
