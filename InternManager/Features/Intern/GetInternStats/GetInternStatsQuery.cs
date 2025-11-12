using InternManager.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Intern.GetInternStats
{
    public class GetInternStatsQuery : IRequest<BaseResponse<GetInternStatsResponse>>
    {
        [Required(ErrorMessage = "Type đang trống")]
        public string Type { get; set; } = string.Empty;
    }
}
