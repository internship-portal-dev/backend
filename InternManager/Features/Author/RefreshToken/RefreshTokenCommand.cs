using InternManager.Models;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InternManager.Features.Author.RefreshToken
{
    public class RefreshTokenCommand : IRequest<Unit>
    {
        [Required(ErrorMessage = "IdAccount đang trống")]
        public short IdAccount { get; set; }

        [Required(ErrorMessage = "IdAccount đang trống")]
        public RoleEnum Role { get; set; } 
    }
}
