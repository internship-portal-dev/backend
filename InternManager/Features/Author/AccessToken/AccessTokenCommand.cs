using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Author.AccessToken
{
    public class AccessTokenCommand : IRequest<AccessTokenResponse>
    {
        [Required(ErrorMessage = "IdAccount đang trống")]
        public string IdAccount { get; set; } =string.Empty;

        [Required(ErrorMessage = "Role đang trống")]
        public string Role { get; set; } = string.Empty;
    }
}
