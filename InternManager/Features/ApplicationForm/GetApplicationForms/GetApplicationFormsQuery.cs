using InternManager.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.ApplicationForm.GetApplicationForms
{
    public class GetApplicationFormsQuery : IRequest<BaseResponse<GetApplicationFormsResponse>>
    {
        [Required(ErrorMessage = "Type đang trống")]
        public string type { get; set; } = string.Empty;
    }
}
