using InternManager.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Seminar.AddSeminar
{
    public class AddSeminarCommand : IRequest<BaseResponse>
    {
        [Required(ErrorMessage = "Title đang trống")]
        [MinLength(3,ErrorMessage = "Title phải >3 ký tự")]
        public string Title { get; set; } = null!;
        [Required(ErrorMessage = "Note đang trống")]
        public string Note { get; set; } = null!;
        [Required(ErrorMessage = "Date đang trống")]
        public DateOnly Date { get; set; }
        public List<string> StudentCodeGroup { get; set; } = new();
    }


}
