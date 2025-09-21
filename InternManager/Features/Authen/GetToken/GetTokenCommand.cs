using InternManager.Common.SharedLogic;
using MediatR;

namespace InternManager.Features.Authen.GetToken
{
    public class GetTokenCommand : IRequest<BaseResponse<GetTokenResponse>>
    {
    }
}
