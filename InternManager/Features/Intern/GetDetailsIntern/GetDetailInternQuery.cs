using InternManager.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Intern.GetDetailsIntern
{
    public class GetDetailInternQuery : IRequest<BaseResponse<DetailInternResponse>>
    {
        [Required(ErrorMessage = "Limit đang trống")]
        public int Limit { get; set; }
        public string? Next { get; set; }
        public string? Prev { get; set; }

        [Required(ErrorMessage = "Type đang trống")]
        public string type { get; set; } = string.Empty;
    }
}
