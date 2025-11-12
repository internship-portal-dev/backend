using MediatR;
using InternManager.Common.Utils;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Authen.Login
{
    public class LoginCommand : IRequest<BaseResponse<LoginResponse>>
    {
        [Required(ErrorMessage = "AccountCode đang trống")]
        public string AccountCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pass đang trống")]
        public string Pass { get; set; } = string.Empty;
    }
}
