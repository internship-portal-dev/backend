using InternManager.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Account.ChangeInfo
{
    public class ChangeInfoCommand : IRequest<BaseResponse>
    {
        [Required(ErrorMessage = "OldPass đang trống")]
        public string OldPass { get; set; } = string.Empty;
        [Required(ErrorMessage = "NewPass đang trống")]
        public string NewPass { get; set; } = string.Empty;
    }
}
