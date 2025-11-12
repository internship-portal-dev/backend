using InternManager.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Intern.TimeKeeping
{
    public class TimekeepingCommand : IRequest<BaseResponse>
    {
        [Required(ErrorMessage = "Danh sách chấm công không được để trống")]
        [MinLength(0, ErrorMessage = "Phải có ít nhất 1 bản ghi chấm công")]
        public List<Timekeeping> Timekeepings { get; set; } = new List<Timekeeping>();
    }

    public record Timekeeping
    {
        [Required(ErrorMessage = "Mã sinh viên đang trống")]
        public string StudentCode { get; set; } = string.Empty;
        [Required(ErrorMessage = "Ngày tháng đang trống")]
        public DateTime Date { get; set; }
        [Required(ErrorMessage = "Số giờ đang trống")]
        public short Hours { get; set; }
    }
}
