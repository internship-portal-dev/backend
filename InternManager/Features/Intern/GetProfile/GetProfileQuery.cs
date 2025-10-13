using InternManager.Common.Utils;
using InternManager.Features.Student.GetProfile;
using MediatR;

namespace InternManager.Features.Student.GetStudents
{
    public class GetProfileQuery : IRequest<BaseResponse<GetProfileResponse>>
    {
    }
}
