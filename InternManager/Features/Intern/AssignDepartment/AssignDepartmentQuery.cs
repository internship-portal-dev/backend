using InternManager.Common.Utils;
using MediatR;

namespace InternManager.Features.Intern.AssignDepartment
{
    public class AssignDepartmentQuery : IRequest<BaseResponse<AssignDepartmentResponse>>
    {
    }
}
