using InternManager.Common.Utils;
using InternManager.Features.Intern.GetDetailsIntern;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Intern.SearchInters
{
    public class FilterInternsQuery : IRequest<BaseResponse<DetailInternResponse>>
    {
        public string? Keyword { get; set; }

        [Required(ErrorMessage = "Type đang trống")]
        public string Type { get; set; } = string.Empty;

        public string? Status { get; set; }

        public string? Position { get; set; }

        [Required(ErrorMessage = "Limit đang trống")]
        public int Limit { get; set; }
        public string? Next { get; set; }
        public string? Prev { get; set; }
    }
}