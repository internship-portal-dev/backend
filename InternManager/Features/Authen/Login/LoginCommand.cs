using MediatR;
using InternManager.Common.SharedLogic;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Authen.Login
{
    public class LoginCommand : IRequest<BaseResponse<LoginResponse>>
    {
        [Required(ErrorMessage="StudentID đang trống")]
        public string studentID { get; set; } = string.Empty;

        [Required(ErrorMessage ="Pass đang trống")]
        public string Pass { get; set; } = string.Empty;
    }
}
