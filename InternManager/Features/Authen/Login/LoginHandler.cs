using InternManager.Common.SharedLogic;
using MediatR;
using InternManager.Models;
using Microsoft.EntityFrameworkCore;
using InternManager.Features.Author.AccessToken;
using InternManager.Features.Author.RefreshToken;

namespace InternManager.Features.Authen.Login
{
    public class LoginHandler : IRequestHandler<LoginCommand, BaseResponse<LoginResponse>>
    {
        //kiểm tra id pass, trả về at
        private readonly InternManagerContext _dbContext;
        private readonly IMediator _mediator;

        public LoginHandler(InternManagerContext dbContext, IMediator mediator)
        {
            _dbContext = dbContext;
            _mediator = mediator;
        }

        public async Task<BaseResponse<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var account = await _dbContext.Accounts.AsNoTracking().FirstOrDefaultAsync(o=>o.Id == request.studentID,cancellationToken);

            if (account == null || !BCrypt.Net.BCrypt.Verify(request.Pass, account.Password))
                return new BaseResponse<LoginResponse> { Message = "ID hoặc mật khẩu không đúng" };
            var AT = await _mediator.Send(new AccessTokenCommand
            {
                IdAccount = account.Id,
                Role = account.Role,
            });

            var RT = await _mediator.Send(new RefreshTokenCommand
            {
                IdAccount = account.Id,
                Role = account.Role,
            });

            return new BaseResponse<LoginResponse>
            {
                Success = true,
                Data = new LoginResponse
                {
                    AT = RT.RT
                }
            }; 
        }
    }
}
