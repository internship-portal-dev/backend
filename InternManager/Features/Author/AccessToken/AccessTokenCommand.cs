using InternManager.Models;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Author.AccessToken
{
    public class AccessTokenCommand : IRequest<AccessTokenResponse>
    {
        [Required(ErrorMessage = "IdAccount đang trống")]
        public string IdAccount { get; set; } =string.Empty;

        [Required(ErrorMessage = "Role đang trống")]
        public RoleEnum Role { get; set; }
        [Required(ErrorMessage = "Department đang trống")]
        public int Department { get;set; }

        public int? Faculty { get; set; }
    }
}
