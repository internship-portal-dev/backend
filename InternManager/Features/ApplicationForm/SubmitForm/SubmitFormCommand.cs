using InternManager.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.ApplicationForm.SubmitForm
{
    public class SubmitFormCommand : IRequest<BaseResponse>
    {
        [Required(ErrorMessage = "Mã sinh viên đang trống")]
        [StringLength(9, MinimumLength = 9, ErrorMessage = "Mã sinh viên phải có 9 ký tự")]
        public string StudentCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ và tên đang trống")]
        public string FullName { get; set; } = string.Empty!;

        [Required(ErrorMessage = "Lớp đang trống")]
        public string Class { get; set; } = string.Empty!;

        [Required(ErrorMessage = "Email đang trống")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = string.Empty!;

        [Required(ErrorMessage = "Số điện thoại đang trống")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string PhoneNumber { get; set; } = string.Empty!;

        [Required(ErrorMessage = "CCCD/CMND đang trống")]
        public string IdCard { get; set; } = string.Empty!;

        public bool IsFirst { get; set; } = false;

        [Required(ErrorMessage = "Vui lòng chọn khoa")]
        public short IdFaculty { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn đơn vị")]
        public short IdDepartment { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn vị trí")]
        public short IdPosition { get; set; }
    }
}
