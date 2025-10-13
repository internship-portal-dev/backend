using InternManager.Common.Utils;
using MediatR;

namespace InternManager.Features.Apartment.GetDashboard
{
    public class GetDashboardQuery : IRequest<BaseResponse<GetDashboardResponse>>
    {
     public int Limit { get; set; }
     public int? LastId { get; set; }
    }
}
