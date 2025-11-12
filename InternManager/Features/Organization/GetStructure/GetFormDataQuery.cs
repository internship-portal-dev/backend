using InternManager.Common.Utils;
using MediatR;

namespace InternManager.Features.Organization.GetStructure
{
    public class GetFormDataQuery : IRequest<BaseResponse<GetFormDataResponse>>
    {
    }
}
