//using InternManager.Common.Utils;
//using InternManager.Features.Author.AccessToken;
//using InternManager.Features.Author.RefreshToken;
//using InternManager.Models;
//using MediatR;
//using Microsoft.EntityFrameworkCore;

//namespace InternManager.Features.Authen.GetToken
//{ //kiểm tra rt trong cookie và db, xóa rt cũ trong db, cấp lại token mới
//    public class GetTokenHandler : IRequestHandler<GetTokenCommand, BaseResponse<GetTokenResponse>>
//    {
//        private readonly InternManagerContext _dbContext;
//        private readonly IHttpContextAccessor _httpContextAccessor;
//        private readonly IMediator _mediator;

//        public GetTokenHandler(InternManagerContext dbContext, IHttpContextAccessor httpContextAccessor, IMediator mediator)
//        {
//            _dbContext = dbContext;
//            _httpContextAccessor = httpContextAccessor;
//            _mediator = mediator;
//        }

//        public async Task<BaseResponse<GetTokenResponse>> Handle(GetTokenCommand request, CancellationToken cancellationToken)
//        {
//            var rtCookie = _httpContextAccessor.HttpContext?.Request.Cookies["mjdwuw"];
//            if (string.IsNullOrEmpty(rtCookie)) return new BaseResponse<GetTokenResponse> { Message = "Có lỗi xảy ra" };

//            var hashRT = Hash.GetHash(rtCookie);
//            var rtDb = await _dbContext.RefreshTokens.Include(p=>p.Account).AsNoTracking().FirstOrDefaultAsync(o=>o.Value == hashRT);
//            if (rtDb == null) return new BaseResponse<GetTokenResponse> { Message = "Có lỗi xảy ra" };

//            var AT = await _mediator.Send(new AccessTokenCommand
//            {
//                IdAccount = rtDb.Account.Id,
//                Role = rtDb.Account.Role,
//            });

//            var RT = await _mediator.Send(new RefreshTokenCommand
//            {
//                IdAccount = rtDb.Account.Id,
//                Role = rtDb.Account.Role,
//            });
//            _dbContext.RefreshTokens.Remove(rtDb);
//            await _dbContext.SaveChangesAsync(cancellationToken);
//            var wrapped = new BaseResponse<GetTokenResponse>
//            {
//                Success = true,
//                Message = "test",
//                Data = new GetTokenResponse { AT = "test123" }
//            };
//            Console.WriteLine($"Wrapped: {System.Text.Json.JsonSerializer.Serialize(wrapped)}");
//            return new BaseResponse<GetTokenResponse>
//            {
//                Success = true,
//                Data = new GetTokenResponse
//                {
//                    AT = AT.AccessToken
//                }
//            };

//        }
//    }
//}
