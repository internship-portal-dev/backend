using InternManager.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Faculty.GetDashboard
{
    public class GetDashboardFacultyQuery :IRequest<BaseResponse<GetDashboardFacultyResponse>>
    {
        [Required(ErrorMessage = "Limit đang rỗng")]
        public int Limit { get; set; }
        public string? LastId { get; set; }

        [Required(ErrorMessage = "Direction đang rỗng")]
        [RegularExpression("(?i)^(next|prev)$", ErrorMessage = "Direction chỉ được phép là 'next' hoặc 'prev'")]
        public string Direction { get; set; } = string.Empty;
    }
}
