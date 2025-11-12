using InternManager.Common.Utils;
using InternManager.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InternManager.Features.Account.AddLecturer
{
    public class AddLecturerHandler : IRequestHandler<AddLecturerCommand, BaseResponse>
    {
        private readonly InternManagerContext _dbContext;

        public AddLecturerHandler(InternManagerContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BaseResponse> Handle(AddLecturerCommand request, CancellationToken cancellationToken)
        {
            var existingLecturer = await _dbContext.Lecturers
                .AnyAsync(l => l.LecturerCode == request.LecturerCode, cancellationToken);

            if (existingLecturer)
                return new BaseResponse { Message = "Mã giảng viên đã tồn tại" };

            var existingAccount = await _dbContext.Accounts
                .AnyAsync(a => a.AccountCode == request.LecturerCode, cancellationToken);

            if (existingAccount)
                return new BaseResponse { Message = "Tài khoản đã tồn tại" };

            var department = await _dbContext.Departments
                .FirstOrDefaultAsync(d => d.Id == request.IdDepartment, cancellationToken);

            if (department == null)
                return new BaseResponse { Message = "Không tìm thấy đơn vị" };

            short? idFaculty;
            RoleEnum role;

            if (request.IdFaculty.HasValue)
            {
                idFaculty = request.IdFaculty.Value;
                role = RoleEnum.khoa;

                var facultyExists = await _dbContext.Faculties
                    .AnyAsync(f => f.Id == idFaculty, cancellationToken);

                if (!facultyExists)
                    return new BaseResponse { Message = "Không tìm thấy khoa" };

                if (department.IdFaculty != idFaculty)
                    return new BaseResponse { Message = "Đơn vị không thuộc khoa đã chọn" };
            }
            else
            {
                role = RoleEnum.donvi;
                idFaculty = department.IdFaculty;
            }

            var newAccount = new Models.Account
            {
                AccountCode = request.LecturerCode,
                Password = Hash.GetHash(request.LecturerCode), 
                Role = role
            };

            await _dbContext.Accounts.AddAsync(newAccount, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var newLecturer = new Models.Lecturer
            {
                LecturerCode = request.LecturerCode,
                FullName = request.FullName,
                PhoneNumber = request.PhoneNumber,
                IdAccount = newAccount.Id,
                IdFaculty = idFaculty,
                IdDepartment = request.IdDepartment
            };

            await _dbContext.Lecturers.AddAsync(newLecturer, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new BaseResponse
            {
                Success = true,
                Message = "Thêm giảng viên thành công"
            };
        }
    }
}
