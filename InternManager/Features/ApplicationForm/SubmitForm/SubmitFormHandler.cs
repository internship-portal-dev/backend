using InternManager.Common.Utils;
using InternManager.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InternManager.Features.ApplicationForm.SubmitForm
{
    public class SubmitFormHandler : IRequestHandler<SubmitFormCommand, BaseResponse>
    {
        private readonly InternManagerContext _dbContext;

        public SubmitFormHandler(InternManagerContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BaseResponse> Handle(SubmitFormCommand request, CancellationToken cancellationToken)
        {
            var validationTask = Task.WhenAll(
                _dbContext.Faculties.AnyAsync(f => f.Id == request.IdFaculty, cancellationToken),
                _dbContext.Departments.AnyAsync(d => d.Id == request.IdDepartment, cancellationToken),
                _dbContext.Positions.AnyAsync(p => p.Id == request.IdPosition, cancellationToken)
            );
            var validationResults = await validationTask;

            if (!validationResults[0])
                return new BaseResponse { Message = "Khoa không tồn tại" };
            if (!validationResults[1])
                return new BaseResponse { Message = "Đơn vị không tồn tại" };
            if (!validationResults[2])
                return new BaseResponse { Message = "Vị trí không tồn tại" };

            var existing = await _dbContext.ApplicationForms
                .Where(p => p.StudentCode == request.StudentCode
                            || p.Email == request.Email
                            || p.PhoneNumber == request.PhoneNumber
                            || p.IdCard == request.IdCard)
                .FirstOrDefaultAsync(cancellationToken);

            if (existing != null)
            {
                if (existing.StudentCode == request.StudentCode)
                    return new BaseResponse { Message = "Mã sinh viên đã được đăng ký" };
                if (existing.Email == request.Email)
                    return new BaseResponse { Message = "Email đã được đăng ký" };
                if (existing.PhoneNumber == request.PhoneNumber)
                    return new BaseResponse { Message = "Số điện thoại đã được đăng ký" };
                if (existing.IdCard == request.IdCard)
                    return new BaseResponse { Message = "Căn cước công dân đã được đăng ký" };
            }

            await _dbContext.ApplicationForms.AddAsync(new Models.ApplicationForm
            {
                StudentCode = request.StudentCode,
                FullName = request.FullName,
                Class = request.Class,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                IdCard = request.IdCard,
                IsFirst = request.IsFirst,
                IdFaculty = request.IdFaculty,
                IdDepartment = request.IdDepartment,
                IdPosition = request.IdPosition,
                Status = FormStatusEnum.pending,
                CreatedAt = DateTime.UtcNow
            }, cancellationToken);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new BaseResponse 
            { 
                Success = true, 
                Message = "Gửi đơn đăng ký thành công" 
            };
        }
    }
}
