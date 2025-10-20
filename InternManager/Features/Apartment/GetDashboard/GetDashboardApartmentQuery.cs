using InternManager.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.department.GetDashboard
{
    public class GetDashboarddepartmentQuery : IRequest<BaseResponse<GetDashboarddepartmentResponse>>
    {

     [Required(ErrorMessage = "Limit đang rỗng")]
     public int Limit { get; set; }
     public string? LastId { get; set; }

     [Required(ErrorMessage = "Direction đang rỗng")]
     [RegularExpression("(?i)^(next|prev)$", ErrorMessage = "Direction chỉ được phép là 'next' hoặc 'prev'")]
     public string Direction { get; set; } = string.Empty;

    }
}
