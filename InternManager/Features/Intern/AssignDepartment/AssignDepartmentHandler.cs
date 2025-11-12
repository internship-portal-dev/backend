using InternManager.Common.Utils;
using InternManager.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace InternManager.Features.Intern.AssignDepartment
{
    public class AssignDepartmentHandler : IRequestHandler<AssignDepartmentQuery, BaseResponse<AssignDepartmentResponse>>
    {
        private readonly InternManagerContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AssignDepartmentHandler(InternManagerContext dbContext, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<BaseResponse<AssignDepartmentResponse>> Handle(AssignDepartmentQuery request, CancellationToken cancellationToken)
        {
            var facultyIdClaim = _httpContextAccessor.HttpContext?.User.FindFirstValue("faculty");
            
            if (string.IsNullOrEmpty(facultyIdClaim) || !short.TryParse(facultyIdClaim, out var facultyId))
                return new BaseResponse<AssignDepartmentResponse>
                {
                    Message = "Có lỗi xảy ra"
                };

            var departments = await _dbContext.Departments
                .Where(d => d.IdFaculty == facultyId)
                .Select(d => new AssignDepartment
                {
                    FullName = d.Name,
                    TotalInterns = d.IdInternsNavi.Count(i => 
                        i.Status == InternStatusEnum.active || 
                        i.Status == InternStatusEnum.paused),
                    ActiveInterns = d.IdInternsNavi.Count(i => i.Status == InternStatusEnum.active),
                    PausedInterns = d.IdInternsNavi.Count(i => i.Status == InternStatusEnum.paused)
                })
                .ToListAsync(cancellationToken);

            return new BaseResponse<AssignDepartmentResponse>
            {
                Success = true,
                Data = new AssignDepartmentResponse
                {
                    Departments = departments
                }
            };
        }
    }
}
