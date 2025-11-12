using InternManager.Common.Utils;
using InternManager.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace InternManager.Features.ApplicationForm.ApproveFaculty
{
    public class ApproveFacultyHandler : IRequestHandler<ApproveFacultyCommand, BaseResponse>
    {
        private readonly InternManagerContext _dbContext;

        public ApproveFacultyHandler(InternManagerContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BaseResponse> Handle(ApproveFacultyCommand request, CancellationToken cancellation)
        {
            var applicationForms = await _dbContext.ApplicationForms
                .Where(af => request.StudentCodes.Contains(af.StudentCode))
                .ToListAsync(cancellation);

            if (applicationForms.Count != request.StudentCodes.Count)
            {
                var foundCodes = applicationForms.Select(af => af.StudentCode).ToList();
                var missingCodes = request.StudentCodes.Except(foundCodes).ToList();
                return new BaseResponse { Message = $"Không tìm thấy đơn đăng ký cho các mã sinh viên: {string.Join(", ", missingCodes)}" };
            }

            foreach (var applicationForm in applicationForms)
            {
                applicationForm.Status = FormStatusEnum.approve_faculty;
            }

            await _dbContext.SaveChangesAsync(cancellation);

            return new BaseResponse { Success = true, Message = "Đã duyệt thành công đơn đăng ký" };
        }
    }
}
