using InternManager.Models;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Author.AccessToken
{
    public class AccessTokenCommand : IRequest<AccessTokenResponse>
    {
        [Required(ErrorMessage = "StudentCode đang trống")]
        public string StudentCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role đang trống")]
        public RoleEnum Role { get; set; }

        public short? IdFaculty { get; set; }
        
        public short? IdDepartment { get; set; }
    }
}
