using InternManager.Common.Utils;
using InternManager.Features.Author.AccessToken;
using InternManager.Features.Author.RefreshToken;
using InternManager.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InternManager.Features.Authen.GetToken
{ //kiểm tra rt trong cookie và db, xóa rt cũ trong db, cấp lại token mới
    public class GetTokenHandler : IRequestHandler<GetTokenCommand, BaseResponse<GetTokenResponse>>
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

        public async Task<BaseResponse<GetTokenResponse>> Handle(GetTokenCommand request, CancellationToken cancellationToken)
        {
            var rtCookie = _httpContextAccessor.HttpContext?.Request.Cookies["mjdwuw"];
            if (string.IsNullOrEmpty(rtCookie)) return new BaseResponse<GetTokenResponse> { Message = "Có lỗi xảy ra" };

            var hashRT = Hash.GetHash(rtCookie);
            var rtDb = await _dbContext.RefreshTokens.Include(p=>p.AccountNavi).AsNoTracking().FirstOrDefaultAsync(o=>o.Value == hashRT);
            if (rtDb == null) return new BaseResponse<GetTokenResponse> { Message = "Có lỗi xảy ra" };

            short? idFaculty = null;
            short? idDepartment = null;

            if (rtDb.AccountNavi.Role == RoleEnum.khoa || rtDb.AccountNavi.Role == RoleEnum.donvi || rtDb.AccountNavi.Role == RoleEnum.admin)
            {
                var lecturer = await _dbContext.Lecturers.AsNoTracking()
                    .FirstOrDefaultAsync(l => l.IdAccount == rtDb.AccountNavi.Id, cancellationToken);

                if (lecturer != null)
                {
                    idFaculty = lecturer.IdFaculty;
                    idDepartment = lecturer.IdDepartment;
                }
            }

            var AT = await _mediator.Send(new AccessTokenCommand
            {
                StudentCode = rtDb.AccountNavi.AccountCode,
                Role = rtDb.AccountNavi.Role,
                IdFaculty = idFaculty,
                IdDepartment = idDepartment
            });

            var RT = await _mediator.Send(new RefreshTokenCommand
            {
                IdAccount = rtDb.AccountNavi.Id,
                Role = rtDb.AccountNavi.Role,
            });

            _dbContext.RefreshTokens.Remove(rtDb);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new BaseResponse<GetTokenResponse>
            {
                Success = true,
                Data = new GetTokenResponse
                {
                    AT = AT.AccessToken
                }
            };

        }
    }
}
