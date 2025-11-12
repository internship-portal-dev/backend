using InternManager.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Organization.AddDepartment
{
    public class AddDepartmentCommand : IRequest<BaseResponse>
    {
        [Required(ErrorMessage = "Name không trống")]
        public string Name { get; set; } = string.Empty;
        public short? IdFaculty { get; set; } 
    }
}
