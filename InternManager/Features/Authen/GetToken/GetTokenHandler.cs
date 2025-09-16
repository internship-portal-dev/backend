using MediatR;
using InternManager.Models;
using InternManager.Common.SharedLogic;
using Microsoft.EntityFrameworkCore;

namespace InternManager.Features.Authen.GetToken
{ //kiểm tra rt trong cookie và db, cấp lại token mới
    public class GetTokenHandler : IRequestHandler<GetTokenCommand, BaseResponse>
    {
        private readonly InternManagerContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMediator _mediator;

        public GetTokenHandler(InternManagerContext dbContext, IHttpContextAccessor httpContextAccessor, IMediator mediator)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
            _mediator = mediator;
        }

        public async Task<BaseResponse> Handle(GetTokenCommand request, CancellationToken cancellationToken)
        {
            var rtCookie = _httpContextAccessor.HttpContext.Request.Cookies["accessToken"];
            if (string.IsNullOrEmpty(rtCookie)) return new BaseResponse { Message = "Có lỗi xảy ra" };

            var rtDb = await _dbContext.RefreshTokens.AsNoTracking().FirstOrDefaultAsync(o=>o.RefreshToken1==rtCookie);
            if (rtDb == null) return new BaseResponse { Message = "Có lỗi xảy ra" };

            var AT = _mediator.Send(new
            {
                IdAccount = rtDb.AccountId,
                role = rtDb.Role,
            });

            var RT = _mediator.Send(new 
            {
                IDAccount = rtDb.AccountId,
                role = rtDb.Role,
            });

            return new BaseResponse { Success = true };
        }
    }
}
