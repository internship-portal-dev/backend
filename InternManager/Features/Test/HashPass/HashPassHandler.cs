using InternManager.Common.SharedLogic;
using MediatR;
using InternManager.Models;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;

namespace InternManager.Features.Test.HashPass
{
    public class HashPassHandler : IRequestHandler<HashPassCommand, BaseResponse>
    {
        private readonly InternManagerContext _dbContext;

        public HashPassHandler(InternManagerContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BaseResponse> Handle(HashPassCommand request, CancellationToken cancellationToken)
        {
            var account = await _dbContext.Accounts.ToListAsync(cancellationToken);

            foreach (var i in account)
            {
                if (!i.Password.StartsWith("$2a$"))
                    i.Password = BCrypt.Net.BCrypt.HashPassword(i.Password);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new BaseResponse { Success = true };
        }
    }
}
