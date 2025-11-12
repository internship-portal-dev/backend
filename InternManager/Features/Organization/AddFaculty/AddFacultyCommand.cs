using InternManager.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Organization.AddFaculty
{
    public class AddFacultyCommand : IRequest<BaseResponse>
    {
        [Required(ErrorMessage = "Name đang trống")]
        public string Name { get; set; } = string.Empty;
    }
}
