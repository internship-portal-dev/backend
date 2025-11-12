using InternManager.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Intern.ExportIntern
{
    public class ExportInternQuery : IRequest<byte[]>
    {
        [Required(ErrorMessage = "Type đang trống")]
        public string Type { get; set; } = string.Empty;
    }
}