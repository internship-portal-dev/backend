using MediatR;
using InternManager.Models;
using InternManager.Common.SharedLogic;

namespace InternManager.Features.Author.RefreshToken
{
    public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, RefreshTokenResponse>
    {
        //tạo rt mới, lưu db đã hash
        private readonly InternManagerContext _dbContext;

        public RefreshTokenHandler(InternManagerContext db)
        {
            _dbContext = db;
        }

        public async Task<RefreshTokenResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var RT = Guid.NewGuid().ToString().ToLower();
            var hashRT = Hash.GetHash(RT);

            _dbContext.RefreshTokens.Add(new Models.RefreshToken
            {
                RefreshToken1 = hashRT,
                Role = request.Role,
                AccountId = request.IdAccount
            });

            await _dbContext.SaveChangesAsync();

            return new RefreshTokenResponse { RT = RT };
        }
    }
}
