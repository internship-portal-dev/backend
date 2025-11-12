namespace InternManager.Features.Intern.CompleteEarly
{
    using InternManager.Common.Utils;
    using InternManager.Models;
    using MediatR;
    using Microsoft.EntityFrameworkCore;
    using System.Security.Claims;

    public class CompleteEarlyHandler : IRequestHandler<CompleteEarlyCommand, BaseResponse>
    {
        private readonly InternManagerContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CompleteEarlyHandler(InternManagerContext dbContext, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<BaseResponse> Handle(CompleteEarlyCommand request, CancellationToken cancellationToken)
        {
            var intern = await _dbContext.Interns
                .Where(i => i.StudentCode == request.StudentCode)
                .FirstOrDefaultAsync(cancellationToken);

            if (intern == null)
                return new BaseResponse { Message = "Không tìm thấy sinh viên" };

            intern.Status = InternStatusEnum.done;

            _dbContext.Interns.Update(intern);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new BaseResponse { Success = true, Message = "Đánh dấu hoàn thành sớm thành công" };
        }
    }
}
