using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Author.RefreshToken
{
    public class RefreshTokenCommand : IRequest<RefreshTokenResponse>
    {
        [Required(ErrorMessage = "IdAccount đang trống")]
        public string IdAccount { get; set; } = string.Empty;

        [Required(ErrorMessage = "IdAccount đang trống")]
        public string Role { get; set; } = string.Empty;
    }
}
