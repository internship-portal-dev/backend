using InternManager.Common.Utils;
using InternManager.Features.Intern.GetProfile;
using MediatR;

namespace InternManager.Features.Intern.GetStudents
{
    public class GetProfileQuery : IRequest<BaseResponse<GetProfileResponse>>
    {
    }
}
