using InternManager.Common.Configuration;
using MediatR;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace InternManager.Features.Author.AccessToken
{
    public class AcessTokenHandler : IRequestHandler<AccessTokenCommand, AccessTokenResponse>
    {
        //tạo at jwt mới
        private readonly JwtSettings _jwtSetting;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AcessTokenHandler(IOptions<JwtSettings> jwtSetting, IHttpContextAccessor httpContextAccessor)
        {
            _jwtSetting = jwtSetting.Value;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<AccessTokenResponse> Handle(AccessTokenCommand request, CancellationToken cancellationToken)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, request.IdAccount.ToString()),
                new Claim(ClaimTypes.Role, request.Role.ToString()),
                new Claim("department",request.Department.ToString()),
                new Claim("faculty",request.Faculty?.ToString() ?? string.Empty)
            };

            var tokenDesc = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                NotBefore = DateTime.Now,
                Issuer = _jwtSetting.Issuer,
                Audience = _jwtSetting.Audience,
                Expires = DateTime.Now.AddHours(_jwtSetting.Exp),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSetting.Key)),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDesc);
            var jwtToken = tokenHandler.WriteToken(token);
            return new AccessTokenResponse { AccessToken = jwtToken };
        }
    }
}
