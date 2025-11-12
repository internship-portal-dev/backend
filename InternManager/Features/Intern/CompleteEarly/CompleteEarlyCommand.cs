namespace InternManager.Features.Intern.CompleteEarly
{
    using InternManager.Common.Utils;
    using MediatR;
    using System.ComponentModel.DataAnnotations;

    public class CompleteEarlyCommand : IRequest<BaseResponse>
    {
        [Required(ErrorMessage = "Mã sinh viên đang trống")]
        public string StudentCode { get; set; } = string.Empty;
    }
}
