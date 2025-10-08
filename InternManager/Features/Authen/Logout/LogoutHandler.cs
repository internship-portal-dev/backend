//using MediatR;
//using InternManager.Models;
//using InternManager.Common.Utils;
//using Microsoft.EntityFrameworkCore;

//namespace InternManager.Features.Authen.Logout
//{
//    public class LogoutHandler : IRequestHandler<LogoutCommand, Unit>
//    {
//        // xóa rt trong cookie và db
//        private readonly InternManagerContext _dbContext;
//        private readonly IHttpContextAccessor _httpContextAccessor;

//        public LogoutHandler(InternManagerContext dbcontext, IHttpContextAccessor http)
//        {
//            _dbContext = dbcontext;
//            _httpContextAccessor = http;
//        }

//        public async Task<Unit> Handle(LogoutCommand request, CancellationToken cancellationToken)
//        {
//            var rtCookie = _httpContextAccessor.HttpContext?.Request.Cookies["mjdwuw"];
//            _httpContextAccessor.HttpContext?.Response.Cookies.Delete("mjdwuw");
//            var hashRT = "";
//            if (!string.IsNullOrEmpty(rtCookie)) hashRT = Hash.GetHash(rtCookie);
//            var delRT = await _dbContext.RefreshTokens.FirstOrDefaultAsync(o => o.Value == hashRT);
//            if (delRT != null) _dbContext.RefreshTokens.Remove(delRT);
//            await _dbContext.SaveChangesAsync();
//            return Unit.Value;
//        }
//    }
//}
