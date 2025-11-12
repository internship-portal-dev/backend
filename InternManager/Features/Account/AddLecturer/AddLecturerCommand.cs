using InternManager.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Account.AddLecturer
{
    public class AddLecturerCommand : IRequest<BaseResponse>
    {
        [Required(ErrorMessage = "FullName đang trống")]
        [MinLength(4, ErrorMessage = "FullName phải >4 ký tự")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "LecturerCode đang trống")]
        [StringLength(11, MinimumLength = 9, ErrorMessage = "LecturerCode phải từ 9-11 ký tự")]
        public string LecturerCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "PhoneNumber đang trống")]
        [MinLength(10, ErrorMessage = "PhoneNumber phải >10 ký tự")]
        [MaxLength(13, ErrorMessage = "PhoneNumber phải ≤13 ký tự")]
        public string PhoneNumber { get; set; } = string.Empty;
        
        public short? IdFaculty { get; set; }
        
        [Required(ErrorMessage = "IdDepartment đang trống")]
        public short IdDepartment { get; set; }
    }
}
