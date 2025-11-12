using InternManager.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Account.AddSupervisor
{
    public class AddSupervisorCommand : IRequest<BaseResponse>
    {
        [Required(ErrorMessage = "Mã sinh viên đang trống")]
        [MinLength(0, ErrorMessage = "Phải có ít nhất 1 bản ghi")]
        public List<string> StudentCode { get; set; } = new();
    }
}
