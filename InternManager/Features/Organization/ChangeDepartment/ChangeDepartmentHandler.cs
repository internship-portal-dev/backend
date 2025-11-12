using InternManager.Common.Utils;
using InternManager.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InternManager.Features.Organization.ChangeDepartment
{
    public class ChangeDepartmentHandler : IRequestHandler<ChangeDepartmentCommand, BaseResponse>
    {
        private readonly InternManagerContext _dbContext;

        public ChangeDepartmentHandler(InternManagerContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BaseResponse> Handle(ChangeDepartmentCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.OldName) && 
                string.IsNullOrEmpty(request.NewName) && 
                !request.OldIdFaculty.HasValue && 
                !request.NewIdFaculty.HasValue)
                return new BaseResponse { Message = "Không có thông tin nào để thay đổi" };


            var department = await _dbContext.Departments
                .FirstOrDefaultAsync(d => d.Name == request.OldName && d.IdFaculty == request.OldIdFaculty, cancellationToken);

            if (department == null)
                return new BaseResponse { Message = "Không tìm thấy đơn vị cần thay đổi" };

            if (string.IsNullOrEmpty(request.NewName))
            {
                var hasLecturers = await _dbContext.Lecturers
                    .AnyAsync(l => l.IdDepartment == department.Id, cancellationToken);

                if (hasLecturers)
                    return new BaseResponse { Message = "Không thể xóa đơn vị vì còn giảng viên đang sử dụng" };

                var hasInterns = await _dbContext.Interns
                    .AnyAsync(i => i.IdDepartment == department.Id, cancellationToken);

                if (hasInterns)
                    return new BaseResponse { Message = "Không thể xóa đơn vị vì còn sinh viên đang sử dụng" };

                _dbContext.Departments.Remove(department);
                await _dbContext.SaveChangesAsync(cancellationToken);

                return new BaseResponse
                {
                    Success = true,
                    Message = "Xóa đơn vị thành công"
                };
            }

            department.Name = request.NewName;

            if (request.NewIdFaculty.HasValue)
            {
                var facultyExists = await _dbContext.Faculties
                    .AnyAsync(f => f.Id == request.NewIdFaculty.Value, cancellationToken);

                if (!facultyExists)
                    return new BaseResponse { Message = "Không tìm thấy khoa mới" };

                department.IdFaculty = request.NewIdFaculty.Value;
            }
            else department.IdFaculty = null;



            var duplicateName = await _dbContext.Departments
                .AnyAsync(d => d.Name == request.NewName && d.Id != department.Id, cancellationToken);

            if (duplicateName)
                return new BaseResponse { Message = "Tên đơn vị mới đã tồn tại" };

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new BaseResponse
            {
                Success = true,
                Message = "Thành công"
            };
        }
    }
}
