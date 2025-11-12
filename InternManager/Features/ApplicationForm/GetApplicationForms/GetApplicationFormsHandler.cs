using InternManager.Common.Utils;
using MediatR;
using InternManager.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace InternManager.Features.ApplicationForm.GetApplicationForms
{
    public class GetApplicationFormsHandler : IRequestHandler<GetApplicationFormsQuery, BaseResponse<GetApplicationFormsResponse>>
    {
        private readonly InternManagerContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetApplicationFormsHandler(InternManagerContext dbContext, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<BaseResponse<GetApplicationFormsResponse>> Handle(GetApplicationFormsQuery request, CancellationToken cancellationToken)
        {
                var role = "";

                var query = _dbContext.ApplicationForms
                    .Include(af => af.IdFacultyNavi)
                    .Include(af => af.IdDepartmentNavi)
                    .Include(af => af.IdPositionNavi)
                    .AsNoTracking();

                if (request.type == "donvi")
                {
                    role = _httpContextAccessor.HttpContext?.User.FindFirstValue("department");
                    if (!string.IsNullOrEmpty(role) && short.TryParse(role, out var deptId))
                        query = query.Where(i => i.IdDepartment == deptId && i.Status==FormStatusEnum.approve_faculty);
                }
                else
                {
                    role = _httpContextAccessor.HttpContext?.User.FindFirstValue("faculty");
                    if (!string.IsNullOrEmpty(role) && short.TryParse(role, out var facId))
                        query = query.Where(i => i.IdFaculty == facId && i.Status == FormStatusEnum.pending);
                }


                var students = await query.Select(af => new Student
                    {
                        FullName = af.FullName,
                        StudentCode = af.StudentCode,
                        Faculty = af.IdFacultyNavi.Name ,
                        Department = af.IdDepartmentNavi.Name ,
                        Position = af.IdPositionNavi.Name           
                    }).ToListAsync(cancellationToken);

                return new BaseResponse<GetApplicationFormsResponse>
                {
                        Success = true,
                        Data = new GetApplicationFormsResponse { ApplicationForm = students}
                };
        }
    }
}
