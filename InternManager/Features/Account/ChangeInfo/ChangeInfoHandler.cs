using InternManager.Common.Utils;
using InternManager.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace InternManager.Features.Account.ChangeInfo
{
    public class ChangeInfoHandler : IRequestHandler<ChangeInfoCommand, BaseResponse>
    {
        private readonly InternManagerContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ChangeInfoHandler(InternManagerContext dbContext, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<BaseResponse> Handle(ChangeInfoCommand request, CancellationToken cancellationToken)
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
                return new BaseResponse { Message = "Có lỗi xảy ra1"};

            var user = await _dbContext.Accounts.FirstOrDefaultAsync(i=>i.AccountCode==userIdClaim);
            if (user==null)
                return new BaseResponse { Message = "Có lỗi xảy ra2" };


            if(!BCrypt.Net.BCrypt.Verify(request.OldPass, user.Password))
                return new BaseResponse { Message = "Mật khẩu cũ không đúng" };

            user.Password = BCrypt.Net.BCrypt.HashPassword(request.NewPass);
            _dbContext.Update(user);

            await _dbContext.SaveChangesAsync(cancellationToken);
            return new BaseResponse {Success = true ,Message = "Đổi mật khẩu thành công" };
        }
    }
}
