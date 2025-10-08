//using MediatR;
//using InternManager.Models;
//using InternManager.Common.Utils;

//namespace InternManager.Features.Author.RefreshToken
//{
//    public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, Unit>
//    {
//        //tạo rt guid mới,lưu cookie, lưu db đã hash
//        private readonly InternManagerContext _dbContext;
//        private readonly IHttpContextAccessor _httpContextAccessor;

//        public RefreshTokenHandler(InternManagerContext db, IHttpContextAccessor httpContextAccessor)
//        {
//            _dbContext = db;
//            _httpContextAccessor = httpContextAccessor;
//        }

//        public async Task<Unit> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
//        {
//            var RT = Guid.NewGuid().ToString().ToLower();
//            var hashRT = Hash.GetHash(RT);

//            _dbContext.RefreshTokens.Add(new Models.RefreshToken
//            {
//                Value = hashRT,
//                IdUser = request.IdAccount
//            });

//            await _dbContext.SaveChangesAsync();

//            var cookieOptions = new CookieOptions
//            {
//                Expires = DateTime.UtcNow.AddDays(1),
//                HttpOnly = true,
//                Secure = true,
//                SameSite = SameSiteMode.Lax,
//                Path = "/"
//            };
//            _httpContextAccessor.HttpContext?.Response.Cookies.Append("mjdwuw", RT, cookieOptions);

//            return Unit.Value;
//        }
//    }
//}
