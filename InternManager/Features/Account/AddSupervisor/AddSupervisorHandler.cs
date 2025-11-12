using MediatR;
using InternManager.Common.Utils;
using InternManager.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace InternManager.Features.Account.AddSupervisor
{
    public class AddSupervisorHandler : IRequestHandler<AddSupervisorCommand, BaseResponse>
    {
        private readonly InternManagerContext _dbContext;

        public AddSupervisorHandler(InternManagerContext dbContext)
        {
            _dbContext = dbContext;
        }   

        public async Task<BaseResponse> Handle(AddSupervisorCommand request, CancellationToken cancellationToken)
        {
            var validStudentCodes = request.StudentCode
                .Where(code => !string.IsNullOrWhiteSpace(code))
                .Distinct()
                .ToList();

            var interns = await _dbContext.Interns
                .Where(p => validStudentCodes.Contains(p.StudentCode))
                .Include(p => p.IdAccountNavigation)
                .ToListAsync(cancellationToken);

            var notFound = validStudentCodes
                .Except(interns.Select(p => p.StudentCode))
                .ToList();
            if (notFound.Any())
                return new BaseResponse { Message = $"Không tồn tại: {string.Join(", ", notFound)}" };

            foreach (var x in interns)
                x.IdAccountNavigation.Role = RoleEnum.giamsat;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return new BaseResponse
            {
                Success = true,
                Message = "Thêm giám sát viên thành công"
            };
        }
    }
}
