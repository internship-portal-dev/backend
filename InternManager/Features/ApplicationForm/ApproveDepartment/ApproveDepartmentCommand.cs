using InternManager.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Department.ApproveDepartment
{
    public class ApproveDepartmentCommand : IRequest<BaseResponse>
    {
        [Required(ErrorMessage = "Danh sách không được để trống")]
        [MinLength(0, ErrorMessage = "Phải có ít nhất 1 bản ghi")]
        public List<string> StudentCodes { get; set; } = new List<string>();
    }
}
