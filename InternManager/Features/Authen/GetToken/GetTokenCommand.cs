using InternManager.Common.Utils;
using MediatR;

namespace InternManager.Features.Authen.GetToken
{
    public class GetTokenCommand : IRequest<BaseResponse<GetTokenResponse>>
    {
    }
}
